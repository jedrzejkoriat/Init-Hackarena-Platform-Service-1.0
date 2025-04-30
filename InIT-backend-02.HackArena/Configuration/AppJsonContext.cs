using System.Text.Json.Serialization;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using Microsoft.AspNetCore.Mvc;

namespace InIT_backend_02.HackArena.Configuration
{
    [JsonSourceGenerationOptions(WriteIndented = true)]

    [JsonSerializable(typeof(Team))]
    [JsonSerializable(typeof(List<Team>))]

    [JsonSerializable(typeof(Event))]
    [JsonSerializable(typeof(List<Event>))]

    [JsonSerializable(typeof(User))]
    [JsonSerializable(typeof(List<User>))]

    [JsonSerializable(typeof(TaskAssignment))]
    [JsonSerializable(typeof(List<TaskAssignment>))]

    [JsonSerializable(typeof(TaskSubmission))]
    [JsonSerializable(typeof(List<TaskSubmission>))]

    [JsonSerializable(typeof(Admin))]
    [JsonSerializable(typeof(List<Admin>))]

    [JsonSerializable(typeof(CreateTeamModel))]
    [JsonSerializable(typeof(AddUserModel))]
    [JsonSerializable(typeof(IncomingAndEndedEvents))]
    [JsonSerializable(typeof(UserTeamsWithCountModel))]
    [JsonSerializable(typeof(List<UserTeamsWithCountModel>))]
    [JsonSerializable(typeof(TeamWithMemberDetailsModel))]
    [JsonSerializable(typeof(List<TeamWithMemberDetailsModel>))]
    [JsonSerializable(typeof(CreateNewUserModel))]
    [JsonSerializable(typeof(List<CreateNewUserModel>))]
    [JsonSerializable(typeof(GetUserModel))]
    [JsonSerializable(typeof(List<GetUserModel>))]
    [JsonSerializable(typeof(ProblemDetails))]
    [JsonSerializable(typeof(AddTaskAssignmentModel))]
    [JsonSerializable(typeof(AddTaskSubmissionModel))]
    public partial class AppJsonContext : JsonSerializerContext
    {
    }
}
