namespace Match.Domain.Score
{
    internal static class ScoreRules
    {
        public static readonly IMatchCompleteRule RegularMatchRule = new RegularLimitScoreRule(7);
    }
}