namespace Hospital.DTOs;

public class GetPatientDto
{
    public string Pesel { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public int Age { get; set; }
    public string Sex { get; set; } = default!;

    public List<AdmissionDetailsDto> Admissions { get; set; } = new();
    public List<BedAssignmentDetailsDto> BedAssignments { get; set; } = new();
}