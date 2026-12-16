using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService identityService;

        public AuthenticationService(IIdentityService identityService)
        {
            this.identityService = identityService;
        }
        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            var userResult = await identityService.FindUserByEmailAsync(loginDto.Email);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Errors);

            var passwordResult = await identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Errors);
            if(!passwordResult.Data)
                return Result<UserDto>.Fail(Error.UnAuthorised("Invalid Email or Password"));
            return Result<UserDto>.Ok(new UserDto()
            {
                Email = loginDto.Email,
                DesplayName = userResult.Data.DisplayName,
                Token = "Token"
            });
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
           var userResult = await identityService.CreateUserAsync(registerDto,ct);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Errors);
            return Result<UserDto>.Ok(new UserDto()
            {
                Email = registerDto.Email,
                DesplayName = registerDto.DisplayName,
                Token = "Token"
            });
        }
    }
}
    