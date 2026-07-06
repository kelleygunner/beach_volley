using System;
using Match.Domain.Rally.Processors;
using Match.Domain.Teams;

namespace Match.Domain.Rally
{
    internal struct RallyResult
    {
        public Team WinningTeam { get; set; }

        public bool IsComplete;
        public static RallyResult Empty => new RallyResult()
        {
            IsComplete = false
        };

        private static RallyResult GetReceptionFailedResult(Team winningTeam) => new ()
        {
            WinningTeam = winningTeam,
            IsComplete = true
        };

        private static RallyResult GetServeFailedResult(Team winningTeam) => new ()
        {
            WinningTeam = winningTeam,
            IsComplete = true
        };
        
        private static RallyResult GetAttackResult(Team winningTeam) => new ()
        {
            WinningTeam = winningTeam,
            IsComplete = true
        };

        public static RallyResult Resolve<T>(Team winTeam) where T : IRallyProcessor
        {
            switch (typeof(T))
            {
                case var t when t == typeof(ServeProcessor):
                    return GetServeFailedResult(winTeam);
                case var t when t == typeof(AttackProcessor):
                    return GetAttackResult(winTeam);
            }

            throw new Exception("Unknown rally processor type");
        }
    }
}