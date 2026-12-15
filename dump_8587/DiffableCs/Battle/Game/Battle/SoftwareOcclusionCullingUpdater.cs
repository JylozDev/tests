namespace Game.Battle;

public class SoftwareOcclusionCullingUpdater : IUpdater
{
	private readonly SoftwareOcclusionCullingController _softwareOcclusionCullingController; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x28
	private readonly SoftwareOcclusionCullingSettings _softwareOcclusionCullingSettings; //Field offset: 0x30

	public SoftwareOcclusionCullingUpdater(SoftwareOcclusionCullingController softwareOcclusionCullingController, SoftwareOcclusionCullingData[] softwareOcclusionCullingDataViews, BattleModel battleModel, GlobalModel globalModel, InBattleSettingsModel inBattleSettingsModel, SoftwareOcclusionCullingSettings softwareOcclusionCullingSettings) { }

	public override void Update() { }

}

