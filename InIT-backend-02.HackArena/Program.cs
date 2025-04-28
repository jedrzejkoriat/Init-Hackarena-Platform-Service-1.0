using InIT_backend_02.HackArena.Configuration;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using InIT_backend_02.HackArena.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using InIT_backend_02.HackArena.Services;
using MongoDB.Bson;
using Microsoft.AspNetCore.Builder;
using AutoMapper;
using Microsoft.Extensions.Logging;
using System.Reflection.PortableExecutable;

namespace InIT_backend_02.HackArena
{
    // ADD TASK ANSWER
    // ENDPOINT: POST /taskAnswers/{taskId}
    // JWT: userId
    // BODY: string teamId, string taskId, string answer
    // SAVE: ObjectId teamId, ObjectId taskId, int score, string date, string answer
    // COLLECTION: TaskAnswers
    // REPONSE: Ok/Unauthorized/Problem

    // SAVE TASK:
    // ENDPOINT: POST /tasks
    // JWT: userId
    // BODY: string taskContent, string taskName
    // SAVE: ObejctId id, string name, string taskContent
    // COLLECTION: Tasks
    // REPONSE: Ok/Unauthorized/Problem

    // GET TASK: ObjectId, string name- string taskContent - Tasks Collection
    // ENDPOINT: GET /tasks/{taskId}
    // JWT: userId
    // COLLECTION: TaskAnswers
    // RESPONSE: Ok(download task.md file)/Unauthorized/Problem

    public class Program
    {
        public static async Task Main(string[] args)
        {
            // ============================= CONFIGURE BUILDER =============================
            DotNetEnv.Env.Load();

            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
            });

            // ============================= GET ENVIRONMENT VARIABLES =============================

            string port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
            builder.WebHost.UseKestrel(options =>
            {
                options.ListenAnyIP(int.Parse(port));
            });

            string[] allowedOrigins = Environment.GetEnvironmentVariable("ALLOWED_ORIGINS")?.Split(",") ?? new string[] { "http://localhost:5000", "http://localhost:5001" };
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            string jwtSecretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY");
            if (jwtSecretKey.IsNullOrEmpty())
            {
                throw new Exception("JWT_SECRET_KEY is not set.");
            }
            JwtService tokenValidator = new JwtService(jwtSecretKey);

            string mongoDbConnectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
            if (mongoDbConnectionString.IsNullOrEmpty())
            {
                throw new Exception("DB_CONNECTION_STRING is not set.");
            }
            MongoDbClient mongoDbClient = new MongoDbClient(mongoDbConnectionString);

            string registerApiUrl = Environment.GetEnvironmentVariable("INIT_REGISTER_API_URL");
            if (registerApiUrl.IsNullOrEmpty())
            {
                throw new Exception("INIT_REGISTER_API_URL is not set.");
            }

            string apiKey = Environment.GetEnvironmentVariable("INIT_API_KEY");
            if (apiKey.IsNullOrEmpty())
            {
                throw new Exception("INIT_API_KEY is not set.");
            }

            // ============================= LOGGER =============================

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.SetMinimumLevel(LogLevel.Information);

            ILoggerFactory loggerFactory = builder.Services
            .BuildServiceProvider()
            .GetRequiredService<ILoggerFactory>();

            var startupLogger = loggerFactory.CreateLogger<Program>();

            // ============================= INITIALIZE HACK ARENA SERVICE =============================

            IHackArenaService hackArenaService = new HackArenaService(
                new TeamRepository(
                    mongoDbClient.GetTeamsCollection(),
                    loggerFactory.CreateLogger<TeamRepository>(),
                    new RegisterApiService(
                        new HttpClient(),
                        registerApiUrl,
                        loggerFactory.CreateLogger<RegisterApiService>(),
                        apiKey
                    )
                ),
                new EventRepository(
                    mongoDbClient.GetEventsCollection(),
                    loggerFactory.CreateLogger<EventRepository>(),
                    new MapperConfiguration(cfg =>
                    {
                        cfg.AddProfile<MapperConfig>();
                    }).CreateMapper()
                ), 
                new UserRepository(
                    mongoDbClient.GetUsersCollection(),
                    loggerFactory.CreateLogger<UserRepository>()
                ),
                loggerFactory.CreateLogger<HackArenaService>(),
                    new MapperConfiguration(cfg =>
                    {
                        cfg.AddProfile<MapperConfig>();
                    }).CreateMapper()
                );

            // ============================= BUILD =============================

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseCors("CorsPolicy");
            }

            // ============================= ENDPOINTS =============================

            var api = app.MapGroup("/");

            // GET: /users/{userId}/teams
            app.MapGet("/users/{userId}/teams", async (HttpContext context, string userId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                List<UserTeamsWithCountModel> teams = new List<UserTeamsWithCountModel>();
                try
                {
                    teams = await hackArenaService.GetUserTeamsWithCountAsync(ObjectId.Parse(userId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(teams);
            });

            // GET: /users/{userId}/events
            api.MapGet("/users/{userId}/events", async (HttpContext context, string userId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                IncomingAndEndedEvents events = new IncomingAndEndedEvents();
                try
                {
                    events = await hackArenaService.GetUserIncomingAndEndedEventsAsync(ObjectId.Parse(userId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(events);
            });

            // GET: /users/{userId}/teams/{teamId}
            app.MapGet("/users/{userId}/teams/{teamId}", async (HttpContext context, string userId, string teamId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                TeamWithMemberDetailsModel team = new TeamWithMemberDetailsModel();
                try
                {
                    team = await hackArenaService.GetTeamWithMemberDetailsAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(team);
            });

            // POST: /teams + body {JSON} 
            api.MapPost("/teams", async (HttpContext context, CreateTeamModel createTeamModel) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogWarning("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    try
                    {
                        await hackArenaService.CreateTeamSignedOutAsync(createTeamModel);
                    }
                    catch (Exception ex)
                    {
                        startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                        return Results.Problem(ex.Message);
                    }
                }
                else
                {
                    var requesterId = tokenValidator.UserId;
                    var requesterEmail = tokenValidator.Email;
                    try
                    {
                        await hackArenaService.CreateTeamAsync(createTeamModel, requesterEmail, ObjectId.Parse(requesterId), token);
                    }
                    catch (Exception ex)
                    {
                        startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                        return Results.Problem(ex.Message);
                    }
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("Team created.");
            });

            // DELETE: /teams/{id}
            api.MapDelete("/teams/{teamId}", async (HttpContext context, string teamId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.DeleteTeamAsync(ObjectId.Parse(teamId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("Team deleted.");
            });

            // PATCH: /teams/{id}/members/{userId}/accept-invite
            api.MapPatch("/teams/{teamId}/members/{userId}/accept-invite", async (HttpContext context, string teamId, string userId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.AcceptInviteAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("Invitation accepted.");
            });

            // PATCH: /teams/{id}/members/{userId}/decline-invite
            api.MapPatch("/teams/{teamId}/members/{userId}/decline-invite", async (HttpContext context, string teamId, string userId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.DeclineTeamAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("Invitation declined.");
            });


            // PATCH: /teams/{id}/members/{userId}/leave-team
            api.MapPatch("/teams/{teamId}/members/{userId}/leave-team", async (HttpContext context, string teamId, string userId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.DeclineTeamAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("Team left.");
            });


            // PATCH: /teams/{id}/members/{userId}/remove-user
            api.MapPatch("/teams/{teamId}/members/{userId}/remove-user", async (HttpContext context, string teamId, string userId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.RemoveUserFromTeamAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("User removed.");
            });

            // PATCH: /teams/{id}/members/{userId}/add-user + body {JSON}
            api.MapPatch("/teams/{teamId}/add-user", async (HttpContext context, AddUserModel addUserModel, string teamId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.AddUserAsync(ObjectId.Parse(teamId), addUserModel.Email, ObjectId.Parse(requesterId), token);
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("User added.");
            });

            // PATCH: /teams/{id}/members/{userId}/change-leader
            api.MapPatch("/teams/{teamId}/members/{userId}/change-leader", async (HttpContext context, string teamId, string userId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.ChangeLeaderAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("Team leader changed.");
            });

            // PATCH: /teams/{teamId}/events/{eventId}/assign-to-event
            api.MapPatch("/teams/{teamId}/events/{eventId}/assign-to-event", async (HttpContext context, string teamId, string eventId) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }
                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.AssignTeamToEventAsync(ObjectId.Parse(teamId), ObjectId.Parse(eventId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("Event assigned to team.");
            });

            app.Run();
        }
    }
}
