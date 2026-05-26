namespace Hospital.DTOs;

public class BedDetailsDto
{
    public int Id { get; set; }

    public BedTypeDetailsDto BedType { get; set; } = default!;
    public RoomDetailsDto Room { get; set; } = default!;
}