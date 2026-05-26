using Hospital.DTOs;
using Hospital.Services;
using Microsoft.AspNetCore.Mvc;
using Hospital.Exceptions;

namespace Hospital.Controllers;


[Route("[controller]")]
[ApiController]
public class HospitalController : ControllerBase
{
    private readonly DbService _service;
    
    public  HospitalController(DbService service)
    {
        _service = service;
    }

    [HttpGet("patients")]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var patients = await _service.GetPatientsAsync(search);
        return Ok(patients);
    }

    [HttpPost("patients/{pesel}/bedassignments")]
    public async Task<IActionResult> CreateBedAssignment(
        string pesel,
        [FromBody] CreateBedAssignmentDto dto)
    {
        try
        {
            await _service.CreateBedAdmissionAsync(dto, pesel);
            return Created();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

}