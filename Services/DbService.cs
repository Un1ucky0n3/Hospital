using Hospital.Data;
using Hospital.DTOs;
using Hospital.Exceptions;
using Hospital.Models;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Services;

public class DbService : IDbService
{
    private readonly HospitalContext _context;

    public DbService(HospitalContext context)
    {
        this._context = context;
    }
    
    public async Task<List<GetPatientDto>> GetPatientsAsync(string? search)
    {
        var query = _context.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();

            query = query.Where(p =>
                EF.Functions.Like(p.FirstName.ToLower(), $"%{search}%") ||
                EF.Functions.Like(p.LastName.ToLower(), $"%{search}%"));
        }

        return await query
            .Select(p => new GetPatientDto
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female",

                Admissions = p.Admissions
                    .Select(a => new AdmissionDetailsDto
                    {
                        Id = a.Id,
                        AdmissionDate = a.AdmissionDate,
                        DischargeDate = a.DischargeDate,

                        Ward = new WardDetailsDto
                        {
                            Id = a.Ward.Id,
                            Name = a.Ward.Name,
                            Description = a.Ward.Description
                        }
                    })
                    .ToList(),

                BedAssignments = p.BedAssignments
                    .Select(ba => new BedAssignmentDetailsDto
                    {
                        Id = ba.Id,
                        From = ba.From,
                        To = ba.To,

                        Bed = new BedDetailsDto
                        {
                            Id = ba.Bed.Id,

                            BedType = new BedTypeDetailsDto
                            {
                                Id = ba.Bed.BedType.Id,
                                Name = ba.Bed.BedType.Name,
                                Description = ba.Bed.BedType.Description
                            },

                            Room = new RoomDetailsDto
                            {
                                Id = ba.Bed.Room.Id,
                                HasTv = ba.Bed.Room.HasTv,

                                Ward = new WardDetailsDto
                                {
                                    Id = ba.Bed.Room.Ward.Id,
                                    Name = ba.Bed.Room.Ward.Name,
                                    Description = ba.Bed.Room.Ward.Description
                                }
                            }
                        }
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task CreateBedAdmissionAsync(CreateBedAssignmentDto dto, string pesel)
    {
        if (dto.From >= dto.To)
        {
            throw new NotFoundException(
                "The start date must be earlier than the end date."
            );
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Pesel == pesel);

            if (patient == null)
            {
                throw new NotFoundException(
                    $"Patient with PESEL '{pesel}' was not found."
                );
            }

            var beds = await _context.Beds
                .Include(b => b.BedType)
                .Include(b => b.Room)
                .ThenInclude(r => r.Ward)
                .Where(b =>
                    b.BedType.Name == dto.BedType &&
                    b.Room.Ward.Name == dto.Ward)
                .ToListAsync();

            if (!beds.Any())
            {
                throw new NotFoundException(
                    $"No beds of type '{dto.BedType}' found in ward '{dto.Ward}'."
                );
            }

            Bed? availableBed = null;

            foreach (var bed in beds)
            {
                bool isOccupied = await _context.BedAssignments
                    .AnyAsync(a =>
                        a.BedId == bed.Id &&
                        dto.From < a.To &&
                        dto.To > a.From);
                if (!isOccupied)
                {
                    availableBed = bed;
                    break;
                }
            }

            if (availableBed == null)
            {
                throw new NotFoundException(
                    $"No available beds of type '{dto.BedType}' " +
                    $"in ward '{dto.Ward}' for selected period."
                );
            }

            var assignment = new BedAssignment
            {
                PatientPesel = patient.Pesel,
                BedId = availableBed.Id,
                From = dto.From,
                To = dto.To
            };

            await _context.BedAssignments.AddAsync(assignment);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}