using Match.Application;
using Match.Application.Flow;
using Match.Contracts;
using UnityEngine;

namespace Match.Composition
{
    internal class TestBootstrap : MonoBehaviour
    {
        private void Start()
        {
            var matchFlow = new MatchFlow();
            IMatchService matchCoordinator = new MatchCoordinator(matchFlow);
            matchCoordinator.StartMatch(new MatchStartInfo());
        }
    }
}