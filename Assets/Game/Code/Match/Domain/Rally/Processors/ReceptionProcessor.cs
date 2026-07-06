using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Match.Domain.Rally.Processors
{
    internal class ReceptionProcessor : IRallyProcessor
    {
        public async UniTask<ProcessResult> Execute(RallyContext context)
        {
            await UniTask.Delay(50);
            Debug.Log("Received");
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