using HealthDummyProvider.Data;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace HealthDummyProvider.Controllers
    {
    [ApiController]
    [Route("healthapi/[controller]")]
    public class PatientDummyController : ControllerBase
        {
        private readonly DummyDbContext _dummyContext;

        public PatientDummyController(DummyDbContext dummyContext)
            {
            _dummyContext = dummyContext;
            }

        [HttpGet("{idNum}")]
        public IActionResult GetPatientByPassportNumber([DefaultValue("123456789")] string idNum)
            {
            var patient = _dummyContext.Patients.FirstOrDefault(p => p.patientID == idNum);

            if (patient == null)
                return NotFound($"No patient found with ID {idNum}");

            return Ok(patient);
            }
        }
    }
