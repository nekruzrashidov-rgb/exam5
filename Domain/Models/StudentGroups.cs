namespace Domain.Models;

public class StudentGroups
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public DateTime JoinedDate { get; set; }
}
