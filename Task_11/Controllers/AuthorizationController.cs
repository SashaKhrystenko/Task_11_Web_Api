using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Task_11.Databases.Interfaces;
using Task_11.Entities;

namespace Task_11.Controllers
{
    [Route("/authorization")]
    public class AuthorizationController : ControllerBase
    {
        private readonly ISelfFinanceApiDbContext _selfFinanceApiDbContext;
        private readonly IConfiguration _configuration;

        public AuthorizationController(ISelfFinanceApiDbContext selfFinanceApiDbContext, IConfiguration configuration)
        {
            if (selfFinanceApiDbContext == null)
            {
                throw new ArgumentNullException(nameof(selfFinanceApiDbContext), $"{nameof(selfFinanceApiDbContext)} is null.");
            }

            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration), $"{nameof(configuration)} is null.");
            }

            _selfFinanceApiDbContext = selfFinanceApiDbContext;
            _configuration = configuration;
        }

        [HttpGet("/login")]
        public IActionResult Login(string userName, string password)
        {
            ApiClientEntity apiClient = _selfFinanceApiDbContext.ApiClients.FirstOrDefault(client =>
                client.Name == userName && client.Secret == password
            );

            if (apiClient == null)
            {
                return Unauthorized();
            }

            string token = GenerateJwtToken(userName);

            return Ok(token);
        }

        private string GenerateJwtToken(string userName)
        {
            Claim[] claims =
            [
                new Claim(JwtRegisteredClaimNames.Sub, userName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ];

            SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JWT:SigningKey")));
            SigningCredentials creds = new(key, SecurityAlgorithms.HmacSha256Signature);

            JwtSecurityToken token = new(
                issuer: _configuration.GetValue<string>("JWT:Issuer"),
                audience: _configuration.GetValue<string>("JWT:Audience"),
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
