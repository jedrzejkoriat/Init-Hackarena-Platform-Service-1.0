using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Models;
using InIT_backend_02.HackArena.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InIT_backend_02.HackArena.Configuration
{
    public class TaskConfig
    {
        public static TaskModel CheckAnswer(string answer, string eventTag)
        {
            switch(eventTag)
            {
                case "ha_2.5":
                    return HackArena25Task.CheckPath(answer);
                default:
                    throw new Exception("Incorrect event tag.");
            }
        }

        public static bool IsHigherBetter(string eventTag)
        {
            switch (eventTag)
            {
                case "ha_2.5":
                    return false;
                default:
                    throw new Exception("Incorrect event tag.");
            }
        }
    }
}
