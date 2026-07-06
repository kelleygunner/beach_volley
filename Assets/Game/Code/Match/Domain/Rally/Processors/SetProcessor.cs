using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Match.Domain.Rally.Processors
{
    public class SetProcessor : IRallyProcessor
    {
        async UniTask<ProcessResult> IRallyProcessor.Execute(RallyContext context)
        {
            await UniTask.Delay(100);
            Debug.Log("Set ball");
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