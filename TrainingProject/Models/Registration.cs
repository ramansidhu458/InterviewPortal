public class Registration
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string EmailId { get; set; }
    public string Password { get; set; }
    public string? Role { get; set; }   // <-- added '?' to allow NULL
}