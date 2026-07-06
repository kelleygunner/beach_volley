namespace Match.Domain.Score
{
    internal class RegularLimitScoreRule : IMatchCompleteRule
    {
        private readonly int _winningScore;

        public RegularLimitScoreRule(int winningScore)
        {
            _winningScore = winningScore;
        }

        public bool CheckComplete(MatchScore matchScore)
        {
            return matchScore.HomeTeamScore >= _winningScore || matchScore.AwayTeamScore >= _winningScore;
        }
    }
}