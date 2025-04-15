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

            // Initialize mongoDbClient
            MongoDbClient mongoDbClient = new MongoDbClient();

            // Initialize teamRepository and userRepository through manual dependency injection
            IUserRepository userRepository = new UserRepository(mongoDbClient.GetUsersCollection());
            ITeamRepository teamRepository = new TeamRepository(mongoDbClient.GetTeamsCollection(), userRepository);

            // Initialize teams API map group
            var teamsApi = app.MapGroup("/teams");

            // ============================= ENDPOINTS =============================

            // POST: /teams
/*            teamsApi.MapPost("/", async (Team team) =>
            {
                await teamRepository.CreateTeamAsync(team);
                return Results.Created($"/{team.Id}", team);
            });

            // PATCH: /teams/{id}/members/{userId}/add-user
            teamsApi.MapPatch("/{id}/members/{userId}/add-user", async (string id, string userId) =>
            {
                var success = await teamRepository.AddUserToTeamAsync(id, userId);
                return success ? Results.NoContent() : Results.NotFound();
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
                var success = await teamRepository.DeleteUserFromTeamAsync(id, userId);
                return success ? Results.NoContent() : Results.NotFound();
            });*/

            app.Run();
        }
    }
}
