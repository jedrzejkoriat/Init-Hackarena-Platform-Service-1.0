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
using Microsoft.AspNetCore.Builder;

namespace InIT_backend_02.HackArena
{
    public class Program
    {
        public static async Task Main(string[] args)
        {

            // ============================= BUILDER =============================

            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Logging
                .ClearProviders()
                .AddConsole()
                .AddDebug()
                .AddOpenTelemetry(options =>
                {
                    options.AddConsoleExporter();
                });

            builder.AddServiceDefaults();

            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
            });

            var app = builder.Build();

            app.MapDefaultEndpoints();

            // ============================= SERVICES =============================

            JwtTokenValidationService tokenValidator = new JwtTokenValidationService();

            MongoDbClient mongoDbClient = new MongoDbClient();

            ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
            {
                builder
                    .AddConsole()
                    .SetMinimumLevel(LogLevel.Information); 
            });

            IHackArenaService hackArenaRepository = new HackArenaService(
                new TeamRepository(mongoDbClient.GetTeamsCollection(), loggerFactory.CreateLogger<TeamRepository>()),
                new EventRepository(mongoDbClient.GetEventsCollection(), loggerFactory.CreateLogger<EventRepository>()),
                new UserRepository(mongoDbClient.GetUsersCollection(), loggerFactory.CreateLogger<UserRepository>()),
                loggerFactory.CreateLogger<HackArenaService>());


            // ============================= ENDPOINTS =============================

            var api = app.MapGroup("/");

            // GET: /users/{userId}/teams
            app.MapGet("/users/{userId}/teams", async (HttpContext context, string userId) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                List<UserTeamsWithCountModel> teams = new List<UserTeamsWithCountModel>();
                try
                {
                    teams = await hackArenaRepository.GetUserTeamsWithCountAsync(ObjectId.Parse(userId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok(teams);
            });

            // GET: /users/{userId}/events
            api.MapGet("/users/{userId}/events", async (HttpContext context, string userId) =>
            {
/*                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }*/

                IncomingAndEndedEvents events = new IncomingAndEndedEvents();
                try
                {
                    events = await hackArenaRepository.GetUserIncomingAndEndedEventsAsync(ObjectId.Parse(userId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok(events);
            });

            // GET: /users/{userId}/teams/{teamId}
            app.MapGet("/users/{userId}/teams/{teamId}", async (HttpContext context, string userId, string teamId) =>
            {
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

                TeamWithMemberDetailsModel team = new TeamWithMemberDetailsModel();
                try
                {
                    team = await hackArenaRepository.GetTeamWithMemberDetailsAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok(team);
            });

            // POST: /teams + body {JSON} 
            api.MapPost("/teams", async (HttpContext context, CreateTeamModel createTeamModel) =>
            {
                var token = context.Request.Cookies["token"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;
                var requesterEmail = tokenValidator.Email;


/*                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];
                var requesterEmail = context.Request.Cookies["requesterEmail"];*/

                if (string.IsNullOrEmpty(createTeamModel.TeamName))
                {
                    return Results.BadRequest("Team name is required.");
                }

                try
                {
                    await hackArenaRepository.CreateTeamAsync(createTeamModel, requesterEmail, ObjectId.Parse(requesterId));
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
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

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
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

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
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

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
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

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

            // PATCH: /teams/{id}/members/{userId}/add-user + body {JSON}
            api.MapPatch("/teams/{teamId}/add-user", async (HttpContext context, AddUserModel addUserModel, string teamId) =>
            {
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

                try
                {
                    await hackArenaRepository.AddUserAsync(ObjectId.Parse(teamId), addUserModel.Email, ObjectId.Parse(requesterId));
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
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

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
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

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

            // PATCH: /teams/{teamId}/events/{eventId}/assign-event
            api.MapPatch("/teams/{teamId}/events/{eventId}/assign-event", async (HttpContext context, string teamId, string eventId) =>
            {
                /*                var token = context.Request.Cookies["token"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    return Results.Unauthorized();
                                }
                                var requesterId = tokenValidator.UserId;*/

                // For testing without JWT token
                var requesterId = context.Request.Cookies["requesterId"];

                try
                {
                    await hackArenaRepository.AssignTeamToEventAsync(ObjectId.Parse(teamId), ObjectId.Parse(eventId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    return Results.Problem(ex.Message);
                }

                return Results.Ok("Event assigned to team.");
            });

            app.Run();

            /* 
             * TODO:
             * -OBJECTID FROM REGISTERDB
             * -LOGGER
             * -SECRETKEY
             */
        }
    }
}
