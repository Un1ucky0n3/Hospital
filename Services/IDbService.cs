using Hospital.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Services;

public interface IDbService
{
    public Task<List<GetPatientDto>> GetPatientsAsync(string? search);
    public Task CreateBedAdmissionAsync(CreateBedAssignmentDto dto, string pesel);
}