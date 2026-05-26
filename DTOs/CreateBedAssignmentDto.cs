namespace Hospital.DTOs;

public class CreateBedAssignmentDto
{
    public DateTime From { get; set; }
    public DateTime? To { get; set; }

    public string BedType { get; set; } = default!;
    public string Ward { get; set; } = default!;
}