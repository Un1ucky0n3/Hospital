namespace Hospital.DTOs;

public class RoomDetailsDto
{
    public string Id { get; set; } = default!;
    public bool HasTv { get; set; }

    public WardDetailsDto Ward { get; set; } = default!;
}