namespace Hospital.DTOs;

public class AdmissionDetailsDto
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }

    public WardDetailsDto Ward { get; set; } = default!;
}