using Cysharp.Threading.Tasks;
using Match.Application.Flow;
using Match.Contracts;

namespace Match.Application
{
    internal class MatchCoordinator : IMatchService
    {
        private readonly IMatchFlow _matchFlow;

        public MatchCoordinator(IMatchFlow matchFlow)
        {
            _matchFlow = matchFlow;
        }
        
        async UniTask<MatchResult> IMatchService.StartMatch(MatchStartInfo matchStartInfo)
        {
            // Load visuals
            // Prepare data flow
            
            var result = await _matchFlow.Run();
            return result;
        }
    }
}
