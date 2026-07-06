using Match.Contracts;
using Match.Domain.Rally;
using Match.Domain.Teams;

namespace Match.Domain.Score
{
    internal struct MatchScore : IMatchScore
    {
        private readonly Team _homeTeam;
        private readonly Team _awayTeam;
        private int _homeTeamScore;
        private int _awayTeamScore;
        public int HomeTeamScore => _homeTeamScore;
        public int AwayTeamScore => _awayTeamScore;

        public MatchScore(Team homeTeam, Team awayTeam)
        {
            _homeTeam = homeTeam;
            _awayTeam = awayTeam;
            _homeTeamScore = 0;
            _awayTeamScore = 0;
        }

        public bool IsMatchOver(IMatchCompleteRule rule) => rule.CheckComplete(this);

        public void AddScore(RallyResult result)
        {
            if (result.WinningTeam == _homeTeam)
            {
                _homeTeamScore++;
            }
            else
            {
                _awayTeamScore++;
            }
        }

        public override bool Equals(object obj)
        {
            if (obj is MatchScore other)
            {
                return _homeTeamScore == other._homeTeamScore && _awayTeamScore == other._awayTeamScore;
            }
            return false;
        }

        public override string ToString()
        {
            return $"{_homeTeamScore}:{_awayTeamScore}";
        }

        public override int GetHashCode()
        {
            return (_homeTeamScore, _awayTeamScore).GetHashCode();
        }
    }
}