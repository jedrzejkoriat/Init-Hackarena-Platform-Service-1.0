using OpenTelemetry.Logs;
using OpenTelemetry.Resources;

namespace InIT_backend_02.HackArena.Configuration
{
    public static partial class LoggerExtensions
    {
        [LoggerMessage(LogLevel.Information, "User `{email}` with ID `{id}` created.")]
        static partial void UserCreated(this ILogger logger, string email, string id);
    }
}
