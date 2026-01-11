using CQRS.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Post.Cmd.Api.Commands;
using Post.Cmd.Api.DTOs;

namespace Post.Cmd.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class NewPostController(ILogger<NewPostController> logger, ICommandDispatcher commandDispatcher) : ControllerBase
    {
        private readonly ILogger<NewPostController> _logger = logger;
        private readonly ICommandDispatcher _commandDispatcher = commandDispatcher;

        [HttpPost]
        public async Task<IActionResult> NewPostAsync(NewPostCommand command)
        {
            _logger.LogInformation("Received NewPostCommand: {CommandId}", command.Id);

            var id = Guid.NewGuid();

            try
            {
                command.Id = id;
                await _commandDispatcher.SendAsync(command);

                _logger.LogInformation("Successfully dispatched NewPostCommand: {CommandId}", command.Id);
                return StatusCode(StatusCodes.Status201Created, new NewPostResponse
                {
                    Message = "New post created successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Client made a bad request: {CommandId}", command.Id);

                return BadRequest(new NewPostResponse
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "An error occurred while processing your request. Please try again later.";
                _logger.LogError(ex, SAFE_ERROR_MESSAGE);
                
                return StatusCode(StatusCodes.Status500InternalServerError, new NewPostResponse
                {
                    Id = id,
                    Message = SAFE_ERROR_MESSAGE
                });
            }
        }
    }
}
