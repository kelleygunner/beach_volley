using Match.Domain.Teams;

namespace Match.Domain.Rally
{
    internal class ProcessResult
    {
        public bool IsSuccess { get; set; }
        
        public Team WinTeam { get; set; }
        public Team LoseTeam { get; set; }
    }
}