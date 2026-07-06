namespace Match.Contracts
{
    public interface IMatchScore
    {
        int HomeTeamScore { get; }
        int AwayTeamScore { get; }
    }
}