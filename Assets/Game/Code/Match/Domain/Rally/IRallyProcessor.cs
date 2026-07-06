using Cysharp.Threading.Tasks;
using Match.Domain.Teams;

namespace Match.Domain.Rally
{
    internal interface IRallyProcessor
    {
        UniTask<ProcessResult> Execute(RallyContext context);
        void Reset();
    }
}