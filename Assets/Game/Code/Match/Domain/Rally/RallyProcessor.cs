using Cysharp.Threading.Tasks;
using Match.Domain.Rally.Processors;
using Match.Domain.Teams;

namespace Match.Domain.Rally
{
    internal class RallyProcessor
    {
        private readonly Team _awayTeam;
        private readonly Team _homeTeam;
        
        private readonly StartRallyProcessor _startRallyProcessor = new();
        private readonly ServePrepareProcessor _servePrepareProcessor = new();
        private readonly ServeProcessor _serveProcessor = new();
        private readonly ReceptionProcessor _receptionProcessor = new();
        private readonly SetProcessor _setProcessor = new();
        private readonly AttackProcessor _attackProcessor = new();
        
        public RallyProcessor(Team homeTeam, Team awayTeam)
        {
            _homeTeam = homeTeam;
            _awayTeam = awayTeam;
        }

        public async UniTask<RallyResult> ProcessRally(Team serveTeam)
        {
            var rallyContext = new RallyContext
            {
                OwnerTeam = serveTeam,
                OpponentTeam = serveTeam == _homeTeam ? _awayTeam : _homeTeam
            };

            // Start Rally Process
            var startRallyResult = await InternalProcess(_startRallyProcessor, rallyContext);
            if (startRallyResult.IsComplete)
                return startRallyResult;
            
            // Serve Ball Preparation
            var servePrepareResult = await InternalProcess(_servePrepareProcessor, rallyContext);
            if (servePrepareResult.IsComplete)
                return servePrepareResult;
            
            // Serve Ball
            var serveResult = await InternalProcess(_serveProcessor, rallyContext);
            if (serveResult.IsComplete)
                return serveResult;

            while (true)
            {
                // Ball Received Successfully, continue the rally
                var receiveResult = await InternalProcess(_receptionProcessor, rallyContext);
                if (receiveResult.IsComplete)
                    return receiveResult;
                
                // Ball Set Successfully, continue the rally
                var setResult = await InternalProcess(_setProcessor, rallyContext);
                if (setResult.IsComplete)
                    return setResult;
                
                // Ball Attacked Successfully, continue the rally
                var attackResult = await InternalProcess(_attackProcessor, rallyContext);
                if (attackResult.IsComplete)
                    return attackResult;
                
                SetNextAttackTeam(ref rallyContext);
            }
        }

        private async UniTask<RallyResult> InternalProcess<T>(T processor, RallyContext context)
            where T : IRallyProcessor
        {
            processor.Reset();
            var processResult = await processor.Execute(context);
            if (processResult.IsSuccess)
                return RallyResult.Empty;
            var rallyResult = RallyResult.Resolve<T>(processResult.WinTeam);
            return rallyResult;
        }
        
        private void SetNextAttackTeam(ref RallyContext context)
        {
            (context.OwnerTeam, context.OpponentTeam) = (context.OpponentTeam, context.OwnerTeam);
        }
    }
}