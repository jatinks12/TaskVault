using Backend_Todo.Application.Managements.AccountManagement.Commands.AuthenticateUser;
using Backend_Todo.Domain.Models.Account;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend_Todo.API.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        public readonly IMediator _mediator;
        HttpContext _httpContext;
        
        public AccountController (IMediator mediator , IHttpContextAccessor httpContext)
        {
            _mediator = mediator;
            _httpContext = httpContext.HttpContext;
        }

        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ResponseModel<UserAuthResult>) , (int)HttpStatusCode.OK)]
        [HttpPost("Login")]
        public async Task<ActionResult> AuthenticateUser([FromBody] AuthenticateUserCommand command)
        {
            return Ok(await _mediator.Send(command));
        }
    }
}
