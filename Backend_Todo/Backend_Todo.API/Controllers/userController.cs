using Backend_Todo.API.Helpers;
using Backend_Todo.Application.Helpers;
using Backend_Todo.Application.Managements.UserManagement.Command.AddUsers;
using Backend_Todo.Application.Managements.UserManagement.Command.ChangePassword;
using Backend_Todo.Application.Managements.UserManagement.Command.DeleteUsers;
using Backend_Todo.Application.Managements.UserManagement.Command.UpdateUsers;
using Backend_Todo.Application.Managements.UserManagement.Queries.GetUserById;
using Backend_Todo.Application.Managements.UserManagement.Queries.GetUsersList;
using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend_Todo.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class userController :ControllerBase
    {
        public readonly IMediator _mediator; 
        
        public userController(IMediator mediator)
        {
            _mediator = mediator; 
        }

        /// <summary> 
        ///  Returns the list of users in database 
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(ResponseModel<UserListVM>),(int)HttpStatusCode.OK)]
        [HttpPost]
        [Route("List")] 
        public async Task<ActionResult> GetUsersList([FromBody]GetUsersListQuery command)
        {
            return Ok(await _mediator.Send(command));
        }


        ///<summary>
        ///Get User by Id. (Date:31-Dec-2026 , Developer: Jatin Kumar Sharma)
        /// </summary>
        /// <param name="Id">The identifier</param>
        /// <returns></returns>
        [HttpGet]
        [Route("{Id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseModel<UserResponse>),(int)HttpStatusCode.OK)]
        [SystemAdminAuthorizeAttribute]
        public async Task<ActionResult> GetUserById(long Id)
        {
            GetUserByIdQuery command = new GetUserByIdQuery() { Id = Id };
            return Ok(await _mediator.Send(command));
        }


        ///<summary>
        /// Add the user by the Admin and HeadQuarter only. 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ResponseModel), (int)HttpStatusCode.OK)]
        [Route("Add")]
        [SystemAdminAuthorizeAttribute]
        public async Task<ActionResult> AddUser([FromBody] AddUserCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

        ///<summary>
        ///Update the user by the Admin and HeadQuarter only. 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ResponseModel), (int)HttpStatusCode.OK)]
        [Route("Update")]
        [SystemAdminAuthorizeAttribute]
        public async Task<ActionResult> UpdateUser([FromBody] UpdateUserCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

        ///<summary>
        /// Delete the user by the Admin and HeadQuarter only. 
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("{Id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ResponseModel),(int)HttpStatusCode.OK)]
        [SystemAdminAuthorizeAttribute]
        public async Task<ActionResult> DeleteUnit (long Id)
        {
            DeleteUserByIdCommand command = new DeleteUserByIdCommand() { Id = Id };
            return Ok(await _mediator.Send(command));
        }

        ///<summary>
        ///Login User can change their password.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangePassword")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ResponseModel), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

    }
}
