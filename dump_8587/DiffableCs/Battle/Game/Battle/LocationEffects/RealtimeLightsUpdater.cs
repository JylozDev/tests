namespace Game.Battle.LocationEffects;

public class RealtimeLightsUpdater : IUpdater
{
	private readonly RealtimeLightsController _realtimeLightsController; //Field offset: 0x10
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x18

	public RealtimeLightsUpdater(RealtimeLightsController realtimeLightsController, InBattleSettingsModel inBattleSettingsModel) { }

	public override void Update() { }

}

