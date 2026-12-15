namespace Game.Battle.Entities.BreakableEffect.Updaters;

public class BreakableEffectsViewUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly BreakableEffectsViewModel _breakableEffectsViewModel; //Field offset: 0x18

	public BreakableEffectsViewUpdater(BattleModel battleModel, BattleScreenContent content, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent) { }

	private void ClearChangedEffects() { }

	public override void Update() { }

}

