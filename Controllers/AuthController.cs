using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegisterAndLogin.Data;
using RegisterAndLogin.DTOs;
using RegisterAndLogin.Models;
using RegisterAndLogin.Service;

namespace RegisterAndLogin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly TokenService _tokenService;
        private readonly AppDbContext _context;
        public AuthController(IMapper mapper,TokenService service,AppDbContext context)
        {
            _context = context;
            _mapper = mapper;
            _tokenService = service;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] Register register)
        {
           var userExist= await _context.Users.AnyAsync(u=>u.Username==register.Username);
            if (userExist ) return BadRequest("User Already Exist");
            var user=_mapper.Map<User>(register);
            user.PasswordHash=BCrypt.Net.BCrypt.HashPassword(register.Password);
            user.Role = string.IsNullOrEmpty(register.Role) ? "User" : register.Role;
            await _context.AddAsync(user);
            await _context.SaveChangesAsync();
            return Ok("Registration successful");
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] Login login )
        {
             var user=await _context.Users.FirstOrDefaultAsync(u=>u.Username==login.Username);
            if (user == null ||  !BCrypt.Net.BCrypt.Verify(login.Password,user.PasswordHash)) return BadRequest("Invalid username or password");
            var token=_tokenService.GenerateToken(user.Username,user.Role);
            var response=_mapper.Map<AuthResponse>(user);
            response.Token=token;
            return Ok(response);
        }
    }
}
