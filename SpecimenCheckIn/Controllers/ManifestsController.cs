using Microsoft.AspNetCore.Mvc;
using SpecimenCheckIn.Business;

namespace SpecimenCheckIn.API.Controllers
{
    [ApiController]
    [Route("api/manifests")]
    public class ManifestsController : ControllerBase
    {
        private readonly IManifestService _service;

        public ManifestsController(IManifestService service)
        {
            _service = service;
        }

        private int LabId => (int)HttpContext.Items["LabId"]!;

        [HttpGet]
        public async Task<IActionResult> GetManifests()
        {
            return Ok(await _service.GetManifests(LabId));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetManifest(int id)
        {
            return Ok(await _service.GetManifest(id, LabId));
        }

        [HttpPost("{id:int}/specimens/{sid:int}/receive")]
        public async Task<IActionResult> Receive(int id, int sid)
        {
            return Ok(await _service.ReceiveSpecimen(id, sid, LabId));
        }

        [HttpPost("{id:int}/specimens/{sid:int}/flag")]
        public async Task<IActionResult> Flag(int id, int sid)
        {
            return Ok(await _service.FlagSpecimen(id, sid, LabId));
        }

        [HttpPost("{id:int}/close")]
        public async Task<IActionResult> Close(int id)
        {
            return Ok(await _service.CloseManifest(id, LabId));
        }
    }
}
