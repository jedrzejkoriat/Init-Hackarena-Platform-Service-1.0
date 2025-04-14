using System.Text.Json.Serialization;
using System.Threading.Tasks;
using InIT_backend_02.HackArena.Configuration;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using InIT_backend_02.HackArena.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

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

            var app = builder.Build();

            // Initialize team repository
            ITeamRepository teamRepository = new TeamRepository();

            // Initialize teams API map group
            var teamsApi = app.MapGroup("/teams");

            // ============================= ENDPOINTS =============================
            
            // GET: /teams
            teamsApi.MapGet("/", async () =>
            {
                var teams = await teamRepository.GetTeamsAsync();
                return teams is not null ? Results.Ok(teams) : Results.NotFound();
            });

            // GET: /teams/{id}
            teamsApi.MapGet("/{id}", async (string id) =>
            {
                var team = await teamRepository.GetTeamAsync(id);
                return team is not null ? Results.Ok(team) : Results.NotFound();
            });

            // POST: /teams
            teamsApi.MapPost("/", async (Team team) =>
            {
                await teamRepository.CreateTeamAsync(team);
                return Results.Created($"/{team.Id}", team);
            });

            // PATCH: /teams/{id}/members/{id}/accept-invite
            teamsApi.MapPatch("/{id}/members/{userId}/accept-invite", async (string id, string userId) =>
            {
                var success = await teamRepository.AcceptInvitationAsync(id, userId);
                return success ? Results.NoContent() : Results.NotFound();
            });

            // PATCH: /teams/{id}/members/{userId}/decline-invite
            teamsApi.MapPatch("/{id}/members/{userId}/decline-invite", async (string id, string userId) =>
            {
                var success = await teamRepository.DeclineInvitationAsync(id, userId);
                return success ? Results.NoContent() : Results.NotFound();
            });

            // PATCH: /teams/{id}/members/{userId}/add-user
            teamsApi.MapPatch("/{id}/members/{userId}/add-user", async (string id, string userId) =>
            {
                var success = await teamRepository.AddUserAsync(id, userId);
                return success ? Results.NoContent() : Results.NotFound();
            });

            app.Run();
        }
    }
}
