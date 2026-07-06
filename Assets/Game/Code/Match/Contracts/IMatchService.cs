using Cysharp.Threading.Tasks;

namespace Match.Contracts
{
    public interface IMatchService
    {
        UniTask<MatchResult> StartMatch(MatchStartInfo matchStartInfo);
    }
}
