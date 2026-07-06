namespace Match.Domain.Score
{
    internal interface IMatchCompleteRule
    {
        bool CheckComplete(MatchScore matchScore);
    }
}