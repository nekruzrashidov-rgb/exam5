namespace Infrastructure.Dtos.StudentsDto;

public class GetStudentsDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Phone { get; set; } = "";
    public double Avg { get; set; }
}
