using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SP2026.Business.Services
{
    public class AuthService : IAuthService
    {
        private const string RefreshTokenCookieName = "refreshToken";

        private readonly IConfiguration _configuration;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRefreshHashTokenRepository _refreshHashTokenRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IValidator<RegisterRequestModel> _validator;

        public AuthService(IConfiguration configuration, IRepository<UserEntity> userRepository, IRefreshHashTokenRepository refreshHashTokenRepository, IHttpContextAccessor httpContextAccessor, IValidator<RegisterRequestModel> validator)
        {
            _configuration = configuration;
            _userRepository = userRepository;
            _refreshHashTokenRepository = refreshHashTokenRepository;
            _httpContextAccessor = httpContextAccessor;
            _validator = validator;
        }

        public async Task<AuthResponseModel?> Register(RegisterRequestModel request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var existingUser = _userRepository.Find(u => u.Email == request.Email).FirstOrDefault();
            if (existingUser != null)
            {
                return null;
            }

            var user = new UserEntity
            {
                Email = request.Email,
                PasswordHash = GetHash(request.Password),
                ProfilePicture = request.ProfilePicture,
                Username = request.Username,
                Plants = new List<PlantEntity>(),
                Images = new List<ImageEntity>(),
                Tips = new List<TipEntity>()
            };

            _userRepository.Add(user);
            await _userRepository.SaveChangesAsync();

            return await GenerateResponse(user);
        }

        public async Task<AuthResponseModel?> Login(LoginRequestModel request)
        {
            var user = _userRepository.Find(u => u.Email == request.Email).FirstOrDefault();
            if (user == null)
            {
                return null;
            }

            var password = GetHash(request.Password);

            if (user.PasswordHash != password)
            {
                return null;
            }

            return await GenerateResponse(user);
        }

        public async Task<AuthResponseModel?> Refresh()
        {
            var refreshTokenValue = _httpContextAccessor.HttpContext?.Request.Cookies[RefreshTokenCookieName];
            if (string.IsNullOrEmpty(refreshTokenValue))
            {
                return null;
            }

            var refreshTokenHash = GetHash(refreshTokenValue);
            var refreshToken = _refreshHashTokenRepository.GetByHashToken(refreshTokenHash); 
            if (refreshToken == null || refreshToken.Expires < DateTime.UtcNow)
            {
                return null;
            }

            var user = _userRepository.GetById(refreshToken.IdUser);
            if (user == null)
            {
                return null;
            }

            return await GenerateResponse(user);
        }

        public bool Logout(Guid userId)
        {
            var user = _userRepository.GetById(userId);
            if (user == null)
            {
                return false;
            }

            _refreshHashTokenRepository.DeleteByUserId(user.Id);
            DeleteRefreshTokenCookie();

            return true;
        }

        private void DeleteRefreshTokenCookie()
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete( RefreshTokenCookieName,
                                                                           new CookieOptions
                                                                           {
                                                                               Secure = true,
                                                                               SameSite = SameSiteMode.None,
                                                                               Path = "/"
                                                                           }
                                                                         );
        }

        private static string GetHash(string password)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        private async Task<AuthResponseModel?> GenerateResponse(UserEntity user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.GivenName, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var expirationMinutes = _configuration.GetValue<int>("Jwt:AccessTokenExpirationMinutes");

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials);

            var refreshTokenValue = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var refreshTokenExpirationDays = _configuration.GetValue<int>("Jwt:RefreshTokenExpirationDays");
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(refreshTokenExpirationDays);

            var refreshToken = new RefreshHashTokenEntity
            {
                HashToken = GetHash(refreshTokenValue),
                Expires = refreshTokenExpiry,
                Created = DateTime.UtcNow,
                IdUser = user.Id
            };

            _refreshHashTokenRepository.DeleteByUserId(user.Id);
            _refreshHashTokenRepository.Create(refreshToken);
            await _refreshHashTokenRepository.SaveChangesAsync();

            SetRefreshTokenCookie(refreshTokenValue, refreshTokenExpiry);

            return new AuthResponseModel
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token)
            };
        }

        private void SetRefreshTokenCookie(string refreshTokenValue, DateTime refreshTokenExpiry)
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Append(
                RefreshTokenCookieName,
                refreshTokenValue,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = refreshTokenExpiry,
                    Path = "/"
                });
        }

    }
}
