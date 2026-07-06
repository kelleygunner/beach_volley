using Match.Domain.Rally;
using Match.Domain.Score;

namespace Match.Contracts
{
    public struct MatchResult
    {
        public IMatchScore GetScore() => Score;
        
        internal MatchScore Score;
        
        internal void Add(RallyResult result)
        {
            // Add Stats
        }

        internal void SetScore(MatchScore score)
        {
            Score = score;
        }
    }
}