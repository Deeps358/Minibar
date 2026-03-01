using AlcoholService.Contracts.Groups;
using AlcoholService.Core.Abstractions;
using AlcoholService.Core.Groups.Commands;
using Framework.EndpointResult;
using Microsoft.AspNetCore.Mvc;
using Shared.Kernel;

namespace AlcoholService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupController : ControllerBase
    {
        [HttpPost("create")]
        [ProducesResponseType<Envelope<string>>(200)]
        [ProducesResponseType<Envelope>(400)]
        [ProducesResponseType<Envelope>(404)]
        [ProducesResponseType<Envelope>(409)]
        [ProducesResponseType<Envelope>(500)]
        public async Task<EndpointResult<string>> Create(
            [FromServices] ICommandHandler<string, CreateGroupCommand> handler,
            [FromBody] CreateGroupRequest createGroupRequest,
            CancellationToken cancellationToken)
        {
            var command = new CreateGroupCommand(createGroupRequest);
            return await handler.Handle(command, cancellationToken);
        }
    }
}
