using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Match.Domain.Rally.Processors
{
    public class StartRallyProcessor : IRallyProcessor
    {
        async UniTask<ProcessResult> IRallyProcessor.Execute(RallyContext context)
        {
            await UniTask.Delay(300);
            Debug.Log("Rally has started");
            return new ProcessResult()
            {
                IsSuccess = true
            };
        }

        public void Reset()
        {
            
        }
    }
}