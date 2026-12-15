namespace Game.Battle.Entities.BreakableEffect.Updaters;

public class BreakableEffectsResetBuildingsUpdater : IUpdater
{
	private readonly ResetBuildingsListModel _resetBuildingsListModel; //Field offset: 0x10
	private readonly BreakableEffectsViewModel _breakableEffectsViewModel; //Field offset: 0x18
	private long _cachedTime; //Field offset: 0x20

	public BreakableEffectsResetBuildingsUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel) { }

	public override void Update() { }

}

