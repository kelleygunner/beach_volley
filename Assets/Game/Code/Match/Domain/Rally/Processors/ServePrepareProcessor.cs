using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Match.Domain.Rally.Processors
{
    internal class ServePrepareProcessor : IRallyProcessor
    {
        async UniTask<ProcessResult> IRallyProcessor.Execute(RallyContext context)
        {
            await UniTask.Delay(100);
            Debug.Log("Serve Prepare");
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