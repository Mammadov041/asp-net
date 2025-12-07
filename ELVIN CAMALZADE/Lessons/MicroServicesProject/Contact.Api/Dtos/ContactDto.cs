namespace Contact.Api.Dtos;
public class ContactDto
{
    // public properties : 
    public int Id { get; set; }
    public string? Firstname { get; set; }
    public string? Lastname { get; set; }
    public string? Fullname => $"{Firstname} {Lastname}";
}
