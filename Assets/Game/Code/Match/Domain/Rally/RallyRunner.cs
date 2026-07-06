using System.Threading.Tasks;
using Match.Domain.Teams;

namespace Match.Domain.Rally
{
    internal class RallyRunner
    {
        private readonly Team _homeTeam;
        private readonly Team _awayTeam;

        public RallyRunner(Team homeTeam, Team awayTeam)
        {
            _homeTeam = homeTeam;
            _awayTeam = awayTeam;
        }
        public async Task<RallyResult> Run(Team serveTeam)
        {
            var rallyProcessor = new RallyProcessor(_homeTeam, _awayTeam);
            var result = await rallyProcessor.ProcessRally(serveTeam);
            return result;
        }
    }
}