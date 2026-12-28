
using Backend_Todo.Application;

using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Entities;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Backend_Todo.Application.Managements.Todo.Commands.AddTodoList;
using Backend_Todo.Application.Managements.Todo.Commands.DeleteTodoList;
using Backend_Todo.Application.Managements.Todo.Commands.UpdateTodoList;
using Backend_Todo.Application.Managements.Todo.Queries.GetAllTodoList;

namespace Backend_Todo.API.Controllers
{
    [Route("api/v1/[Controller]")]
    [ApiController]
    public class TodoController : Controller
    {
        public readonly IMediator _mediator;
        public TodoController(IMediator mediator)
        {
            _mediator = mediator;
        }

       
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseModel<List<TodoList>>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult> GetAllTodoList()
        {
            return Ok(await _mediator.Send(new GetAllTodoListQuery())); 

        }

        /// <summary>
        /// Adds the specified command. (Developer: Jatin Kumar Sharma , Date: 17-12-2026 ) 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseModel),(int)HttpStatusCode.OK)]
        public async Task<ActionResult> AddTodoList([FromBody] AddTodoListCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseModel),(int)HttpStatusCode.OK)]
        public async Task<ActionResult> UpdateTodoList([FromBody] UpdateTodoListCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

        ///<summary>
        ///Delete the todo.(Date:18-Dec-1016, Developer:Jatin Kumar Sharma)
        /// </summary>
        /// <param name="Id">The identifier</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{Id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ResponseModel),(int)HttpStatusCode.OK)]
        public async Task<ActionResult> DeleteUnit(long Id)
        {
            DeleteTodoByIdCommand command = new DeleteTodoByIdCommand() { Id = Id };
            return Ok(await _mediator.Send(command));
        }

    }
}
