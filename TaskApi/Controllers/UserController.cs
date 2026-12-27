using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TaskApi.Dtos.Mappings;
using TaskApi.Dtos.UserDTO;
using TaskApi.Models;
using TaskApi.Repositories;
using TaskApi.Services;

namespace TaskApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        public UserController(IUnitOfWork unit, ITokenService tokenService)
        {
            _unitOfWork = unit;
            _tokenService = tokenService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            var users = await _unitOfWork.UserRepository.GetAllAsync();
            return Ok(users.ToReponseList());
        }

        [HttpGet("{email:required}", Name = "GetUserByEmail")]
        public async Task<ActionResult<User>> GetUserByEmail(string email)
        {
            if (email is null) return BadRequest(new { mensagem = "E-mail não pode ser vazio" });

            var user = await _unitOfWork.UserRepository.GetAsync(u => u.Email == email);

            if (user == null || user.Id == 0) return NotFound(new { mensagem = "E-mail inválido" });

            return Ok(user);
        }

        [HttpPost("/User/Auth")]
        public async Task<ActionResult<LoginResponse>> Auth([FromBody] UserLoginRequest user)
        {
            var userValidation = await _unitOfWork.UserRepository.GetAsync(u => user.Email == u.Email);

            if (userValidation == null || userValidation.Id == 0)
            {
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos" });
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(
                userValidation,
                userValidation.Password,
                user.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos" });
            }

            var token = _tokenService.GenerateToken(userValidation);

            return Ok(new LoginResponse
            { 
                Id = userValidation.Id, 
                Name = userValidation.Name, 
                Email = userValidation.Email, 
                Token = token.Token,
                ExpiresAt = token.ExpiresAt
            });
        }

        [HttpPost]
        public async Task<ActionResult<User>> AddUser(User user)
        {
            if (user == null) return BadRequest(new { mensagem = "Campos inválidos ou não preenchidos" });

            var validateEmailUser = await _unitOfWork.UserRepository.GetAsync(u => u.Email == user.Email);

            if (validateEmailUser is not null)
                return BadRequest(new { mensagem = "E-mail já cadastrado" });

            var passwordHasher = new PasswordHasher<User>();
            user.Password = passwordHasher.HashPassword(user, user.Password);

            var userRepository = await _unitOfWork.UserRepository.CreateAsync(user);
            await _unitOfWork.CommitAsync();

            return CreatedAtRoute("GetUserByEmail", new { email = userRepository.Email }, userRepository);
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteUser(int id)
        {
            if (id <= 0) return BadRequest();

            var user = await _unitOfWork.UserRepository.GetAsync(u => u.Id == id);

            if (user == null) return NotFound();

            await _unitOfWork.UserRepository.SoftDeleteAsync(user);
            await _unitOfWork.CommitAsync();

            return NoContent();
        }
    }
}
