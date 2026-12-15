namespace Game.Battle.EntityModel.Roulette;

public class RouletteModelUpdater : IUpdater
{
	private readonly RouletteEntityModel _entityModel; //Field offset: 0x10
	private readonly int _playerEntityId; //Field offset: 0x18
	private readonly RouletteViewDescriptions _rouletteViewDescriptions; //Field offset: 0x20
	private long _lastUpdateTickIndex; //Field offset: 0x28

	public RouletteModelUpdater(RouletteEntityModel entityModel, int playerEntityId, RouletteViewDescriptions rouletteViewDescriptions, RegisterDisposable registerDisposable) { }

	private static void ClampStackCounts(RouletteChipsStackModel stackModel, int countsRemaining) { }

	private void ClearBetsModel() { }

	private void RecalculateBetsModel() { }

	private static bool TryGetWinningBet(HashSet<RouletteBetDescription> winningBets, out RouletteBetDescription rouletteBetDescription) { }

	public override void Update() { }

}

