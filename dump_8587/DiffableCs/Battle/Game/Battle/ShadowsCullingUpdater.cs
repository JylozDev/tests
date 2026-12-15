namespace Game.Battle;

public class ShadowsCullingUpdater : IUpdater
{
	private readonly ShadowsCullingController _shadowsCullingController; //Field offset: 0x10
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x18
	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x20

	public ShadowsCullingUpdater(ShadowsCullingController shadowsCullingController, ShadowsCullingDataView[] shadowsCullingDataViews, InBattleSettingsModel inBattleSettingsModel) { }

	public override void Update() { }

}

