namespace UIApp.Entities;
public class Contact
{
    // public properties : 
    public int Id { get; set; }
    public string? Firstname { get; set; }
    public string? Lastname { get; set; }
    public string? Fullname => $"{Firstname} {Lastname}";
}
