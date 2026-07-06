using Match.Domain.Teams;

namespace Match.Domain.Rally
{
    public struct RallyContext
    {
        public Team OwnerTeam { get; set; }
        public Team OpponentTeam { get; set; }
    }
}