using Microsoft.AspNetCore.Http;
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

        /// <summary>
        /// Genetete authorization token.
        /// </summary>
        /// <returns>An authorization token.</returns>
        /// <response code="200">Returns authorization token.</response>
        /// <response code="400">Client name or pasword is null or white space.</response>
        /// <response code="401">Client name or pasword is invalid.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("/login")]
        public IActionResult Login(string clientName, string password)
        {
            if (string.IsNullOrWhiteSpace(clientName))
            {
                return BadRequest($"{nameof(clientName)} is null or white space.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return BadRequest($"{nameof(password)} is null or white space.");
            }

            ApiClientEntity apiClient = _selfFinanceApiDbContext.ApiClients.FirstOrDefault(client =>
                client.Name == clientName && client.Secret == password
            );

            if (apiClient == null)
            {
                return Unauthorized("Login or password is wrong.");
            }

            string token = GenerateJwtToken(clientName);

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
