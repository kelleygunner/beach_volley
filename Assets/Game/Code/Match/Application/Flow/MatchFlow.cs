using Cysharp.Threading.Tasks;
using Match.Contracts;
using Match.Domain;
using UnityEngine;

namespace Match.Application.Flow
{
    internal class MatchFlow : IMatchFlow
    {
        public async UniTask<MatchResult> Run()
        {
            Debug.Log("Match: Run");
            var matchRunner = new MatchRunner();
            var result = await matchRunner.Run();
            Debug.Log($"Match finished with score: {result.GetScore()}");
            return result;
        }
    }
}