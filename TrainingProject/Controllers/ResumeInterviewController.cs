using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace TrainingProject.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("[controller]")]
    public class ResumeInterviewController : ControllerBase
    {
        private readonly IConfiguration _configuration;


        private const string AnalysisPrompt = """
            Analyze this resume.

            Identify:

            1. Total experience
            2. Current role
            3. Primary technologies
            4. Secondary technologies
            5. Seniority

            Generate:

            • 10 Beginner questions
            • 10 Intermediate questions
            • 10 Advanced questions

            For every question provide:

            - Technology
            - Difficulty
            - Question
            - Detailed Answer
            - Follow-up Question

            Return valid JSON only. Use this exact schema:
            {
              "totalExperience": "string",
              "currentRole": "string",
              "primaryTechnologies": ["string"],
              "secondaryTechnologies": ["string"],
              "seniority": "string",
              "questions": [
                {
                  "technology": "string",
                  "difficulty": "Beginner|Intermediate|Advanced",
                  "question": "string",
                  "detailedAnswer": "string",
                  "followUpQuestion": "string"
                }
              ]
            }

            Base questions on the candidate's experience and technologies found in the resume.
            """;

        public ResumeInterviewController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Upload a resume and Returns profile summary and interview Q&amp;A from Groq.
        /// </summary>
        [HttpPost("analyze")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AnalyzeResume(IFormFile resume, CancellationToken cancellationToken)
        {
            var apiKey = _configuration["Groq:ApiKey"];
            var model = _configuration["Groq:Model"] ?? "llama-3.3-70b-versatile";

            await using var stream = resume.OpenReadStream();
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory, cancellationToken);
            var fileBytes = memory.ToArray();

            string resumeText;
            try
            {
                resumeText = ExtractPdfText(fileBytes);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Could not read resume text from the uploaded file.", detail = ex.Message });
            }


            // Keep prompt within free-tier context limits
            if (resumeText.Length > 30000)
                resumeText = resumeText[..30000];

            var payload = new
            {
                model,
                temperature = 0.4,
                response_format = new { type = "json_object" },
                messages = new object[]
                {
                    new
                    {
                        role = "system",
                        content = "You are an interview coach. Return valid JSON only. No markdown."
                    },
                    new
                    {
                        role = "user",
                        content = $"{AnalysisPrompt}\n\nResume content:\n{resumeText}"
                    }
                }
            };

            var requestBody = JsonSerializer.Serialize(payload);

            using var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await httpClient.SendAsync(request, cancellationToken);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new { message = "Failed to reach Groq API.", detail = ex.Message });
            }

            var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new
                {
                    message = "Groq API returned an error.",
                    model,
                    detail = responseText
                });
            }

            try
            {
                var json = ExtractModelJson(responseText);
                return Content(json, "application/json");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "Could not parse Groq response as JSON.",
                    model,
                    detail = ex.Message,
                    raw = responseText
                });
            }
        }


        private static string ExtractPdfText(byte[] fileBytes)
        {
            using var document = PdfDocument.Open(fileBytes);
            var builder = new StringBuilder();
            foreach (var page in document.GetPages())
            {
                builder.AppendLine(page.Text);
            }
            return builder.ToString().Trim();
        }

        private static string ExtractModelJson(string groqResponse)
        {
            using var document = JsonDocument.Parse(groqResponse);
            var root = document.RootElement;

            var content = root
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(content))
                throw new InvalidOperationException("Groq returned empty content.");

            var modelText = content.Trim();
            modelText = Regex.Replace(modelText, @"^```(?:json)?\s*", "", RegexOptions.IgnoreCase);
            modelText = Regex.Replace(modelText, @"\s*```$", "");

            using var _ = JsonDocument.Parse(modelText);
            return modelText;
        }
    }

}
