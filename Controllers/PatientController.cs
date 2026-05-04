using Microsoft.AspNetCore.Mvc;
using PatientAPI.Models;

namespace PatientAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientController : ControllerBase
{
    // Hardcoded data til at starte med (senere: database)
    private static List<Patient> _patients = new List<Patient>
    {
        new Patient
        {
            Id = 1,
            Name = "Anders Hansen",
            DateOfBirth = new DateTime(1990, 5, 12),
            PhoneNumber = "12345678"
        },
        new Patient
        {
            Id = 2,
            Name = "Marie Jensen",
            DateOfBirth = new DateTime(1985, 8, 23),
            PhoneNumber = "87654321"
        },
        new Patient
        {
            Id = 3,
            Name = "Peter Larsen",
            DateOfBirth = new DateTime(2010, 3, 15),
            PhoneNumber = null
        }
    };

    // GET: api/patient
    [HttpGet]
    public ActionResult<List<Patient>> GetAllPatients()
    {
        return Ok(_patients);
    }

    // GET: api/patient/1
    [HttpGet("{id}")]
    public ActionResult<Patient> GetPatientById(int id)
    {
        var patient = _patients.FirstOrDefault(p => p.Id == id);

        if (patient == null)
        {
            return NotFound($"Patient med ID {id} findes ikke");
        }

        return Ok(patient);
    }

    // GET: api/patient/adults
    [HttpGet("adults")]
    public ActionResult<List<Patient>> GetAdultPatients()
    {
        var adults = _patients
            .Where(p => p.Age >= 18)
            .OrderBy(p => p.Name)
            .ToList();

        return Ok(adults);
    }

    // POST: api/patient
    [HttpPost]
    public ActionResult<Patient> CreatePatient(Patient patient)
    {
        // Find højeste ID og tilføj 1
        patient.Id = _patients.Any() ? _patients.Max(p => p.Id) + 1 : 1;

        _patients.Add(patient);

        return CreatedAtAction(nameof(GetPatientById), new { id = patient.Id }, patient);
    }
}