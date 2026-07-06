using Cysharp.Threading.Tasks;
using Match.Contracts;
using Match.Domain;

namespace Match.Application.Flow
{
    internal interface IMatchFlow
    {
        UniTask<MatchResult> Run();
    }
}