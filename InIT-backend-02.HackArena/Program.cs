using System.Text.Json.Serialization;
using System.Threading.Tasks;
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

            var app = builder.Build();

            ITeamRepository teamRepository = new TeamRepository();

			// GET: /teams
			app.MapGet("/teams", async () =>
			{
				var teams = await teamRepository.GetTeamsAsync();
				return teams is not null ? Results.Ok(teams) : Results.NotFound();
			});

			// GET: /teams/{id}
			app.MapGet("/teams/{id:string}", async (string id) =>
            {
                var team = await teamRepository.GetTeamAsync(id);
                return team is not null ? Results.Ok(team) : Results.NotFound();
            });

            // PUT: /teams/{id}
            app.MapPut("/teams/{id:string}", async (Team updatedTeam) =>
            {
                var success = await teamRepository.UpdateTeamAsync(updatedTeam);
                return success ? Results.NoContent() : Results.NotFound();
            });

            // POST: /teams
            app.MapPost("/teams", async (Team team) =>
            {
                await teamRepository.CreateTeamAsync(team);
                return Results.Created($"/teams/{team.Id}", team);
            });

            // DELETE: /teams/{id}
            app.MapDelete("/teams/{id:string}", async (string id) =>
            {
                var success = await teamRepository.DeleteTeamAsync(id);
                return success ? Results.NoContent() : Results.NotFound();
            });


            app.Run();
        }
    }
}
