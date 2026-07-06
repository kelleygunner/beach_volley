using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Match.Domain.Rally.Processors
{
    internal class ServeProcessor : IRallyProcessor
    {
        async UniTask<ProcessResult> IRallyProcessor.Execute(RallyContext context)
        {
            await UniTask.Delay(300);
            Debug.Log("Served");
            return new ProcessResult()
            {
                IsSuccess = true,
                WinTeam = context.OpponentTeam
            };
        }

        public void Reset()
        {
            
        }
    }
}