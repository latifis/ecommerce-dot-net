using EcommerceBAL.Responses;
using EcommerceDAL.DTO.Requests;
using EcommerceDAL.Services.User;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsers();
            return Ok(BaseResponse<object>.Success(users, "Users Retrieved Successfully"));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var users = await _userService.GetById(id);
            if (users == null)
            {
                return NotFound(BaseResponse<object>.Failure("User Not Found"));
            }
            return Ok(BaseResponse<object>.Success(users, "User Retrieved Successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserRequest dto)
        {
            var user = await _userService.CreateUser(dto.UserName, dto.Password, dto.IsAdmin);
            return Ok(BaseResponse<object>.Success(user, "User Created Successfully"));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UserUpdateRequest dto)
        {
            var user = await _userService.UpdateUser(id, dto.UserName, dto.ExistingPassword, dto.Password, dto.IsAdmin);
            if (user == null)
            {
                return NotFound(BaseResponse<object>.Failure("User Not Found"));
            }
            return Ok(BaseResponse<object>.Success(user, "User Updated Successfully"));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var result = await _userService.DeleteUser(id);
            if (!result)
            {
                return NotFound(BaseResponse<object>.Failure("User Not Found"));
            }
            return Ok(BaseResponse<object>.Success(null, "User Deleted Successfully"));
        }
    }
}
