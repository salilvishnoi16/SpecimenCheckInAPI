using Microsoft.AspNetCore.Mvc;
using SpecimenCheckIn.Business;

namespace SpecimenCheckIn.API.Controllers
{
    [ApiController]
    [Route("api/manifests")]
    public class ManifestsController : ControllerBase
    {
        private readonly IManifestService _service;

        public ManifestsController(
            IManifestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult>
            GetManifests()
        {
            int labId =
                Convert.ToInt32(
                    HttpContext.Items["LabId"]);

            return Ok(
                await _service.GetManifests(
                    labId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult>
            GetManifest(int id)
        {
            int labId =
                Convert.ToInt32(
                    HttpContext.Items["LabId"]);

            return Ok(
                await _service.GetManifest(
                    id,
                    labId));
        }

        [HttpPost("{id}/specimens/{sid}/receive")]
        public async Task<IActionResult>
            Receive(int id, int sid)
        {
            int labId =
                Convert.ToInt32(
                    HttpContext.Items["LabId"]);

            await _service.ReceiveSpecimen(
                id,
                sid,
                labId);

            return Ok();
        }

        [HttpPost("{id}/specimens/{sid}/flag")]
        public async Task<IActionResult>
            Flag(int id, int sid)
        {
            int labId =
                Convert.ToInt32(
                    HttpContext.Items["LabId"]);

            await _service.FlagSpecimen(
                id,
                sid,
                labId);

            return Ok();
        }

        [HttpPost("{id}/close")]
        public async Task<IActionResult>
            Close(int id)
        {
            int labId =
                Convert.ToInt32(
                    HttpContext.Items["LabId"]);

            await _service.CloseManifest(
                id,
                labId);

            return Ok();
        }
    }
}
