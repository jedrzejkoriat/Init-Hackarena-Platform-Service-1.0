using System.Threading.Tasks;
using InIT_backend_02.HackArena.Configuration;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using InIT_backend_02.HackArena.Repositories;
using InIT_backend_02.HackArena.Services;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            DotNetEnv.Env.Load();

            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
            });

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.SetMinimumLevel(LogLevel.Information);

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

            builder.Services.AddScoped<ITeamRepository, TeamRepository>();
            builder.Services.AddScoped<IEventRepository, EventRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ITaskSubmissionRepository, TaskSubmissionRepository>();
            builder.Services.AddScoped<ITaskAssignmentRepository, TaskAssignmentRepository>();
            builder.Services.AddScoped<IAdminRepository, AdminRepository>();
            builder.Services.AddScoped<IHackArenaService, HackArenaService>();
            builder.Services.AddScoped<IRegisterApiService, RegisterApiService>();
            builder.Services.AddScoped<IMongoDbClientService, MongoDbClientService>();
            builder.Services.AddAutoMapper(typeof(MapperConfig));
            builder.Services.AddAntiforgery();

            var app = builder.Build();
            app.UseAntiforgery();

            if (app.Environment.IsDevelopment())
            {
                app.UseCors("CorsPolicy");
            }

            JwtService tokenValidator = new JwtService();
            var api = app.MapGroup("/");

            // POST: /teams/{teamId}/bot
            app.MapPost("/teams/{teamId}/bot", async (HttpContext context, IFormFile file, ILogger<Program> startupLogger, IHackArenaService hackArenaService, string teamId) =>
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
                    await hackArenaService.UploadFileAsync(file, ObjectId.Parse(teamId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok();
            }).DisableAntiforgery();

            // GET: /teams/{teamId}/bot/info
            app.MapGet("teams/{teamId}/bot/info", async (HttpContext context, string teamId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                FileInformation fileInfo = new FileInformation();
                try
                {
                    fileInfo = await hackArenaService.GetFileInfoAsync(ObjectId.Parse(teamId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(fileInfo);
            });

            // GET: /teams/{teamId}/bot/file
            app.MapGet("teams/{teamId}/bot/file", async (HttpContext context, string teamId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                var adminToken = context.Request.Cookies["jwt-init-admin"];

                try
                {
                    if (!string.IsNullOrEmpty(token) && tokenValidator.ValidateToken(token))
                    {
                        var requesterId = tokenValidator.UserId;
                        IResult file = await hackArenaService.GetFileAsync(ObjectId.Parse(teamId), ObjectId.Parse(requesterId));
                        startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                        return Results.Ok(file);
                    }
                    else if (!string.IsNullOrEmpty(adminToken) && tokenValidator.ValidateToken(adminToken))
                    {
                        var requesterId = tokenValidator.UserId;
                        IResult file = await hackArenaService.GetFileAsync(ObjectId.Parse(teamId), ObjectId.Parse(requesterId));
                        startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                        return Results.Ok(file);
                    }
                    else
                    {
                        startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                        return Results.Unauthorized();
                    }
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }
            });

            // GET: /admin/bots/info
            app.MapGet("teams/bots", async (HttpContext context, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt-init-admin"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                List<FileInformation> fileInfos = new List<FileInformation>();
                try
                {
                    fileInfos = await hackArenaService.GetAllFileInfoAsync(ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(fileInfos);
            });

            // GET: /tasks/{taskId}/teams/{teamId}
            app.MapGet("/tasks/{taskId}/teams/{teamId}", async (HttpContext context, string taskId, string teamId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                /*                var token = context.Request.Cookies["jwt"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/
                TaskSubmission? taskSubmission = new TaskSubmission();
                try
                {
                    taskSubmission = await hackArenaService.GetBestTaskSubmissionAsync(ObjectId.Parse(teamId), ObjectId.Parse(taskId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(taskSubmission);

            });

            // GET: /tasks/{taskId}
            app.MapGet("/tasks/{taskId}", async (HttpContext context, string taskId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                /*                var token = context.Request.Cookies["jwt"];
                                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                                {
                                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                                    return Results.Unauthorized();
                                }

                                var requesterId = tokenValidator.UserId;*/

                List<TaskSubmissionModel> taskSubmissions = new List<TaskSubmissionModel>();
                try
                {
                    taskSubmissions = await hackArenaService.GetBestTaskSubmissionOfEachTeamAsync(ObjectId.Parse(taskId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(taskSubmissions);
            });

            // GET: /events/{eventId}/tasks
            app.MapGet("/events/{eventId}/tasks", async (HttpContext context, string eventId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                TaskAssignment taskAssignment = new TaskAssignment();
                try
                {
                    taskAssignment = await hackArenaService.GetTaskAssignmentAsync(ObjectId.Parse(eventId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(taskAssignment);
            });

            // POST: /taskSubmissions/{taskId}/teams/{teamId} + body {JSON}
            app.MapPost("/taskSubmissions/{taskId}/teams/{teamId}", async (HttpContext context, string taskId, string teamId, AddTaskSubmissionModel addTaskSubmissionModel, ILogger<Program> startupLogger, IHackArenaService hackArenaService) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                TaskModel taskModel = new TaskModel();
                try
                {
                    taskModel = await hackArenaService.AddTaskSubmissionAsync(addTaskSubmissionModel, ObjectId.Parse(teamId), ObjectId.Parse(taskId), ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok(taskModel);
            });

            // POST: /tasks + body {JSON}
            app.MapPost("/tasks", async (HttpContext context, IHackArenaService hackArenaService, AddTaskAssignmentModel addTaskAssignmentModel, ILogger<Program> startupLogger) =>
            {
                startupLogger.LogInformation("Received request: {Method} {Path}", context.Request.Method, context.Request.Path);

                var token = context.Request.Cookies["jwt-init-admin"];
                if (string.IsNullOrEmpty(token) || !tokenValidator.ValidateToken(token))
                {
                    startupLogger.LogError("Unauthorized access: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Unauthorized();
                }

                var requesterId = tokenValidator.UserId;

                try
                {
                    await hackArenaService.AddTaskAssignmentAsync(addTaskAssignmentModel, ObjectId.Parse(requesterId));
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Error processing request: {Method} {Path}", context.Request.Method, context.Request.Path);
                    return Results.Problem(ex.Message);
                }

                startupLogger.LogInformation("Sent response: {StatusCode} {Path}", context.Response.StatusCode, context.Request.Path);
                return Results.Ok("Task created.");
            });


            // GET: /users/{userId}/teams
            app.MapGet("/users/{userId}/teams", async (HttpContext context, string userId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapGet("/users/{userId}/events", async (HttpContext context, string userId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            app.MapGet("/users/{userId}/teams/{teamId}", async (HttpContext context, string userId, string teamId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapPost("/teams", async (HttpContext context, CreateTeamModel createTeamModel, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapDelete("/teams/{teamId}", async (HttpContext context, string teamId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapPatch("/teams/{teamId}/members/{userId}/accept-invite", async (HttpContext context, string teamId, string userId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapPatch("/teams/{teamId}/members/{userId}/decline-invite", async (HttpContext context, string teamId, string userId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapPatch("/teams/{teamId}/members/{userId}/leave-team", async (HttpContext context, string teamId, string userId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapPatch("/teams/{teamId}/members/{userId}/remove-user", async (HttpContext context, string teamId, string userId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapPatch("/teams/{teamId}/add-user", async (HttpContext context, AddUserModel addUserModel, string teamId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapPatch("/teams/{teamId}/members/{userId}/change-leader", async (HttpContext context, string teamId, string userId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
            api.MapPatch("/teams/{teamId}/events/{eventId}/assign-to-event", async (HttpContext context, string teamId, string eventId, IHackArenaService hackArenaService, ILogger<Program> startupLogger) =>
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
