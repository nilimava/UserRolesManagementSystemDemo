using DataAccess.Repositories;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.Extensions.Logging;
using Shared;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Services
{
    public class UserService:IUserService
    {

        private readonly IUserRepository _userRepo;
        private readonly IRoleRepository _roleRepo;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly ILogger<UserService> _logger;


        public UserService(IUserRepository userRepo, IRoleRepository roleRepo, IJwtTokenService jwtTokenService, ILogger<UserService> logger)
        {
            _userRepo = userRepo;
            _roleRepo = roleRepo;
            _jwtTokenService = jwtTokenService;
            _logger = logger;
        }

         
            //This line will:
            // Print to console
            // Write to log file
            //Send to Seq server
            // --------------------------
            // 1️ Register User
            // --------------------------
            public async Task RegisterAsync(RegisterUserDto dto)
            {
                _logger.LogInformation("Register attempt for user {Username}", dto.Username);

                try
                {
                    if (await _userRepo.GetByUsernameAsync(dto.Username) != null)
                    {
                        _logger.LogWarning("Username {Username} already exists", dto.Username);
                        throw new Exception("Username already exists");
                    }

                    var role = await _roleRepo.GetByNameAsync(dto.RoleName);
                    if (role == null)
                    {
                        _logger.LogWarning("Role {RoleName} not found", dto.RoleName);
                        throw new Exception("Role not found");
                    }

                    var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

                    var user = new User
                    {
                        Username = dto.Username,
                        PasswordHash = hashedPassword,
                        RoleId = role.Id
                    };

                    await _userRepo.AddAsync(user);
                    await _userRepo.SaveChangesAsync();

                    _logger.LogInformation("User {Username} registered successfully", dto.Username);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Registration failed for user {Username}", dto.Username);
                    throw; // Let global exception handler handle response
                }
            }

            // --------------------------
            // 2️ Login User
            // --------------------------
            public async Task<string> LoginAsync(LoginDto dto)
            {
                _logger.LogInformation("Login attempt for user {Username}", dto.Username);

                var user = await _userRepo.GetByUsernameAsync(dto.Username);

                if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                {
                    _logger.LogWarning("Login failed for user {Username}", dto.Username);
                    throw new Exception("Invalid username or password");
                }

                var payload = new JwtPayloadDto
                {
                    Username = user.Username,
                    RoleName = user.Role.Name
                };

                var token = _jwtTokenService.GenerateToken(payload);

                _logger.LogInformation("User {Username} logged in successfully", dto.Username);

                return token;
            }

            // --------------------------
            // 3️ Get All Users
            // --------------------------
            public async Task<List<UserDto>> GetAllUsersAsync()
            {
                _logger.LogInformation("Fetching all users");

                try
                {
                    var users = await _userRepo.GetAllAsync();
                    var result = users.Select(u => new UserDto
                    {
                        Username = u.Username,
                        RoleName = u.Role.Name
                    }).ToList();

                    _logger.LogInformation("Fetched {Count} users", result.Count);
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to fetch users");
                    throw; // Let global exception handler return API error
                }
            }
        }
    }