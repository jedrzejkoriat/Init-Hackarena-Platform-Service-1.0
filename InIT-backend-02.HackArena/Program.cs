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
using InIT_backend_02.HackArena.Services;
using MongoDB.Bson;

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

            JwtTokenValidationService tokenValidator = new JwtTokenValidationService();

            MongoDbClient mongoDbClient = new MongoDbClient();

            IHackArenaService hackArenaRepository = new HackArenaService(
                new UserRepository(mongoDbClient.GetUsersCollection()),
                new TeamRepository(mongoDbClient.GetTeamsCollection()));


            // ============================= ENDPOINTS =============================

            var api = app.MapGroup("");

            // POST: /teams + body {JSON} 
            api.MapPost("/teams", async (HttpContext context, CreateTeamModel createTeamModel) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token))
                {
                    return Results.Unauthorized();
                }

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var leaderId = tokenValidator.UserId;
                var leaderEmail = tokenValidator.Email;

                try
                {
                    await hackArenaRepository.CreateTeamAsync(createTeamModel, leaderEmail, ObjectId.Parse(leaderId));
                } 
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("Team created.");
            });

            // PATCH: /teams/{id}/members/{userId}/accept-invite
            api.MapPatch("/teams/{teamId}/members/{userId}/accept-invite", async (HttpContext context, string teamId, string userId) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token))
                {
                    return Results.Unauthorized();
                }

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaRepository.AcceptInviteAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("Invitation accepted.");
            });

            // PATCH: /teams/{id}/members/{userId}/decline-invite
            api.MapPatch("/teams/{teamId}/members/{userId}/decline-invite", async (HttpContext context, string teamId, string userId) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token))
                {
                    return Results.Unauthorized();
                }

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaRepository.DeclineTeamAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("Invitation declined.");
            });


            // PATCH: /teams/{id}/members/{userId}/leave-team
            api.MapPatch("/teams/{teamId}/members/{userId}/leave-team", async (HttpContext context, string teamId, string userId) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token))
                {
                    return Results.Unauthorized();
                }

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaRepository.DeclineTeamAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("Team left.");
            });


            // PATCH: /teams/{id}/members/{userId}/remove-user
            api.MapPatch("/teams/{teamId}/members/{userId}/remove-user", async (HttpContext context, string teamId, string userId) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token))
                {
                    return Results.Unauthorized();
                }

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaRepository.RemoveUserFromTeamAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("User removed.");
            });

            // PATCH: /teams/{id}/members/{userId}/add-user
            api.MapPatch("/teams/{teamId}/add-user", async (HttpContext context, string teamId, string email) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token))
                {
                    return Results.Unauthorized();
                }

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaRepository.AddUserAsync(ObjectId.Parse(teamId), email, ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("User added.");
            });

            // PATCH: /teams/{id}/members/{userId}/change-leader
            api.MapPatch("/teams/{teamId}/members/{userId}/change-leader", async (HttpContext context, string teamId, string userId) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token))
                {
                    return Results.Unauthorized();
                }

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaRepository.ChangeLeaderAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("Team leader changed.");
            });

            // DELETE: /teams/{id}
            api.MapDelete("/teams/{teamId}", async (HttpContext context, string teamId) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token))
                {
                    return Results.Unauthorized();
                }

                if (!tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaRepository.DeleteTeamAsync(ObjectId.Parse(teamId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("Team deleted.");
            });



            app.Run();

            /* 
             * TODO:
             * -endpoint from REGISTER database
             * -TODO email in add-user
             * -logger (open telemetry)
             * -
             */
        }
    }
}
