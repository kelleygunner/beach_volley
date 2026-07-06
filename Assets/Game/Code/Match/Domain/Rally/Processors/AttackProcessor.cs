using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Match.Domain.Rally.Processors
{
    internal class AttackProcessor : IRallyProcessor
    {
        async UniTask<ProcessResult> IRallyProcessor.Execute(RallyContext context)
        {
            await UniTask.Delay(100);
            
            if (Random.Range(0, 2) == 0)
            {
                Debug.Log("Attack Complete the Rally");
                return new ProcessResult()
                {
                    IsSuccess = false,
                    WinTeam = Random.Range(0, 2) == 0 ? context.OpponentTeam : context.OwnerTeam
                };
            }
            Debug.Log("Attack rejected");
            return new ProcessResult()
            {
                IsSuccess = true,
            };
        }

        public void Reset()
        {
            
        }
    }
}