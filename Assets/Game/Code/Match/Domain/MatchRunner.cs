using Cysharp.Threading.Tasks;
using Match.Contracts;
using Match.Domain.Rally;
using Match.Domain.Score;
using Match.Domain.Teams;
using UnityEngine;

namespace Match.Domain
{
    public class MatchRunner
    {
        public async UniTask<MatchResult> Run()
        {
            var homeTeam = new Team("Player");
            var awayTeam = new Team("Opponent");
            
            // Implement for different Modes
            var completeRule = ScoreRules.RegularMatchRule;
            var score = new MatchScore(homeTeam, awayTeam);

            var matchResult = new MatchResult();
            var rallyRunner = new RallyRunner(homeTeam, awayTeam);
            
            var serveTeam = Random.Range(0, 2) == 0 ? homeTeam : awayTeam;
            Debug.Log($"Serve Team: {serveTeam}");
            
            while (!score.IsMatchOver(completeRule))
            {
                var result = await rallyRunner.Run(serveTeam);
                score.AddScore(result);
                matchResult.Add(result);
                serveTeam = result.WinningTeam; // Create a special rule
                Debug.Log("Rally finished, current score: " + score);
            }
            matchResult.SetScore(score);
            
            return matchResult;
        }
    }
}