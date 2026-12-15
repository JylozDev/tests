namespace Game.Battle;

public class RenderersCullingUpdater : IUpdater
{
	private readonly RenderersCullingController _renderersCullingController; //Field offset: 0x10
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x18

	public RenderersCullingUpdater(RenderersCullingController renderersCullingController, RenderersCullingDataView[] renderersDataViews, RenderersVisibility visibility, InBattleSettingsModel inBattleSettingsModel) { }

	public override void Update() { }

}

