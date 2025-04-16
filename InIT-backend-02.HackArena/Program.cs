using InIT_backend_02.HackArena.Configuration;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data.Configuration;
using InIT_backend_02.HackArena.Models;
using InIT_backend_02.HackArena.Repositories;
using OpenTelemetry.Extensions.Hosting;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;

namespace InIT_backend_02.HackArena
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // Building app
            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
            });

            var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder
                .SetMinimumLevel(LogLevel.Information)
                .AddConsole()
                .AddOpenTelemetry();
            });

            builder.Logging.ClearProviders();
            builder.Services.AddOpenTelemetry()
                .ConfigureResource(r => r.AddService(builder.Environment.ApplicationName))
                .WithLogging(logging => logging
                .AddConsoleExporter());

            ILogger logger = loggerFactory.CreateLogger<object>();

            var app = builder.Build();

            // Initialize mongoDbClient
            MongoDbClient mongoDbClient = new MongoDbClient();

            // Initialize hackArenaRepository
            IHackArenaRepository hackArenaRepository = new HackArenaRepository(
                new UserRepository(mongoDbClient.GetUsersCollection()),
                new TeamRepository(mongoDbClient.GetTeamsCollection()));

            // Initialize teams API map group
            var teamsApi = app.MapGroup("/teams");

            // ============================= ENDPOINTS =============================

            // GET: /teams
            teamsApi.MapGet("/", async () =>
            {
                var teams = await hackArenaRepository.GetTeamsAsync();
                return Results.Ok(teams);
            });

            // GET: /teams/{id}
            teamsApi.MapGet("/{id}", async (string id) =>
            {
                var team = await hackArenaRepository.GetTeamAsync(id);
                if (team == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(team);
            });
            app.Run();
        }

        /* 
            GET: /teams                                         RESULT: +JSON
            GET /users/{userId}/teams                           RESULT: +JSON
            GET /users/{userId}/teams/active                    RESULT: +JSON

            POST: /teams + JSON                                 RESULT: +JSON

            PATCH: /teams/{id}/members/{userId}/accept-invite
            PATCH: /teams/{id}/members/{userId}/decline-invite
            PATCH: /teams/{id}/members/{userId}/leave-team
            PATCH: /teams/{id}/members/{userId}/add-user
            PATCH: /teams/{id}/members/{userId}/change-leader
            PATCH: /teams/{id}/members/{userId}/remove-user

            DELETE: /teams/{id}

            TODO:
                -cookies
                -security
                -endpoints
                -responses

                -logging    
         */
    }
}
