using Application.Layer.DataComponentCRUDs.Commands.Create;
using Application.Layer.DataComponentCRUDs.Commands.DeleteById;
using Application.Layer.DataComponentCRUDs.Commands.UpdateById;
using Application.Layer.DataComponentCRUDs.Query.GetAll;
using Application.Layer.DataComponentCRUDs.Query.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Layer.Controllers
{
    [ApiController]
    [Route("api/datacomponent")]
    public class DataComponentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DataComponentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllDataComponents()
        {
            var result = await _mediator.Send(new DataComponentGetAllQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetDataComponentById(int id)
        {
            var result = await _mediator.Send(new DataComponentGetByIdQuery(id));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> CreateDataComponent([FromBody] DataComponentCreateCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateDataComponentById(int id, [FromBody] DataComponentUpdateByIdCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDataComponentById(int id)
        {
            await _mediator.Send(new DataComponentDeleteByIdCommand(id));
            return NoContent();
        }
    }
}
