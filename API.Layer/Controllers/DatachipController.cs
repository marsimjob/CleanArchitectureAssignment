using Application.Layer.DatachipCRUDs.Commands;
using Application.Layer.DatachipCRUDs.Commands.DeleteById;
using Application.Layer.DatachipCRUDs.Create;
using Application.Layer.DatachipCRUDs.Query.GetAll;
using Application.Layer.DatachipCRUDs.Query.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Layer.Controllers
{
    [ApiController]
    [Route("api/datachip")]
    public class DatachipController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DatachipController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllDatachips()
        {
            var result = await _mediator.Send(new DatachipGetAllQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetDatachipById(int id)
        {
            var result = await _mediator.Send(new DatachipGetByIdQuery(id));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDatachipById(int id)
        {
            await _mediator.Send(new DatachipDeleteByIdCommand(id));
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateDatachipById(int id, [FromBody] DatachipUpdateByIdCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateDatachip([FromBody] DatachipCreateCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }
    }
}
