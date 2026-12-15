namespace Game.Battle;

public class WaterUpdater : IUpdater
{
	private readonly WaterController _waterController; //Field offset: 0x10
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x18
	private readonly WaterQuadTreeQualitySettings _waterQuadTreeQualitySettings; //Field offset: 0x20

	public WaterUpdater(WaterController waterController, InBattleSettingsModel inBattleSettingsModel, WaterQuadTreeQualitySettings waterQuadTreeQualitySettings) { }

	public override void Update() { }

}

