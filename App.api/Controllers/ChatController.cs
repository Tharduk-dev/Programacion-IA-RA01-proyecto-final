using App.Models.Models;
using App.Models.Endpoints;
using App.api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.api.Controllers
{
    [ApiController]
    [Authorize]
    [Route(ApiRoutes.Chat.Prefix)]
    public class ChatController(MCPClientService mcpClientService) : ControllerBase
    {
        private readonly MCPClientService _mcpClientService = mcpClientService;

        [HttpPost(ApiRoutes.Chat.SendMessageEndpoint)]
        public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request, CancellationToken cancellationToken)
        {
            var response = await _mcpClientService.ChatAsync(request.Message, cancellationToken);

            return Ok(new ChatResponse{Message = response});
        }
    }
}
