using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using User.API.DTOs.Requests;
using User.API.DTOs.Responses;
using User.Application.DTOs;
using User.Application.Features.Users.DeleteUser;
using User.Application.Features.Users.GetUserById;
using User.Application.Features.Users.GetUsers;
using User.Application.Features.Users.LoginUser;
using User.Application.Features.Users.PromoteUser;
using User.Application.Features.Users.RegisterUser;
using User.Domain.Enums;

namespace User.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly RegisterUserHandler _registerUserHandler;
        private readonly LoginUserHandler _loginUserHandler;
        private readonly PromoteUserHandler _promoteUserHandler;
        private readonly GetUserByIdHandler _getUserByIdHandler;
        private readonly GetUsersHandler _getUsersHandler;
        private readonly DeleteUserHandler _deleteUserHandler;


        public UsersController(
            RegisterUserHandler registerUserHandler,
            LoginUserHandler loginUserHandler,
            PromoteUserHandler promoteUserHandler,
            GetUserByIdHandler getUserByIdHandler,
            GetUsersHandler getUsersHandler,
            DeleteUserHandler deleteUserHandler)
        {
            _registerUserHandler = registerUserHandler;
            _loginUserHandler = loginUserHandler;
            _promoteUserHandler = promoteUserHandler;
            _getUserByIdHandler = getUserByIdHandler;
            _getUsersHandler = getUsersHandler;
            _deleteUserHandler = deleteUserHandler;
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(RegisterUserResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register(
            RegisterUserRequest request)
        {
            var command = new RegisterUserCommand(
                request.Email,
                request.Password);

            var userId = await _registerUserHandler.Handle(command);

            return StatusCode(
                StatusCodes.Status201Created,
                new RegisterUserResponse(userId));
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(
            LoginUserRequest request)
        {
            var command = new LoginUserCommand(
                request.Email,
                request.Password);

            var result = await _loginUserHandler.Handle(command);

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:guid}/promote")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse),StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse),StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse),StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Promote(Guid id)
        {
            var command = new PromoteUserCommand(id);

            await _promoteUserHandler.Handle(command);

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetUserByIdQuery(id);

            var user = await _getUserByIdHandler.Handle(query);

            return Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll(
        [FromQuery] UserRole? role)
        {
            var query = new GetUsersQuery(role);

            var users = await _getUsersHandler.Handle(query);

            return Ok(users);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var currentUserId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var command = new DeleteUserCommand(
                id,
                currentUserId);

            await _deleteUserHandler.Handle(command);

            return NoContent();
        }
    }
}