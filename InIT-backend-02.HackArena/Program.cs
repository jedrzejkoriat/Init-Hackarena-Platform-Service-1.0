using InIT_backend_02.HackArena.Configuration;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using InIT_backend_02.HackArena.Models;
using InIT_backend_02.HackArena.Repositories;
using OpenTelemetry.Extensions.Hosting;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace InIT_backend_02.HackArena
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // ============================= BUILDER =============================

            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
            });

            var app = builder.Build();

            // ============================= SERVICES =============================

            JwtTokenValidator tokenValidator = new JwtTokenValidator();

            MongoDbClient mongoDbClient = new MongoDbClient();

            IHackArenaRepository hackArenaRepository = new HackArenaRepository(
                new UserRepository(mongoDbClient.GetUsersCollection()),
                new TeamRepository(mongoDbClient.GetTeamsCollection()));


            // ============================= ENDPOINTS =============================

            var teamsApi = app.MapGroup("/teams");

            // GET: /teams/{id}
            teamsApi.MapGet("/{id}", async (string teamId, HttpContext context) =>
            {
                var authorizationHeader = context.Request.Headers["Autorization"].ToString();
                if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
                {
                    return Results.Unauthorized();
                }

                var token = authorizationHeader.Substring("Bearer ".Length).Trim();

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var userId = tokenValidator.UserId;
                var email = tokenValidator.Email;

                var team = await hackArenaRepository.GetTeamAsync(teamId);
                if (team == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(team);
            });

            app.Run();





            /* 
                TODO:
                    -responses 
                    -validation

                    -cookies
                    -token
                    -endpoints

                    -logging    
             */
        }
    }
}
