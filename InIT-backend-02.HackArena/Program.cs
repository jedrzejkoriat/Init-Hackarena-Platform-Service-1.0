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
            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
            });

            var app = builder.Build();

            ITeamRepository teamRepository = new TeamRepository();

            var teamsApi = app.MapGroup("/teams");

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

            // PUT: /teams/{id}
            teamsApi.MapPut("/{id}", async (Team updatedTeam) =>
            {
                var success = await teamRepository.UpdateTeamAsync(updatedTeam);
                return success ? Results.NoContent() : Results.NotFound();
            });

            // POST: /teams
            teamsApi.MapPost("/", async (Team team) =>
            {
                await teamRepository.CreateTeamAsync(team);
                return Results.Created($"/{team.Id}", team);
            });

            // DELETE: /teams/{id}
            app.MapDelete("/{id}", async (string id) =>
            {
                var success = await teamRepository.DeleteTeamAsync(id);
                return success ? Results.NoContent() : Results.NotFound();
            });


            app.Run();
        }
    }
}
