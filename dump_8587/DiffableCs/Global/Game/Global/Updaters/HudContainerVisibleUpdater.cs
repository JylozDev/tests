namespace Game.Global.Updaters;

public class HudContainerVisibleUpdater : IUpdater
{
	private readonly GameObject _hudContainer; //Field offset: 0x10
	private readonly ScreenOpenChecker _checker; //Field offset: 0x18
	private bool _isShow; //Field offset: 0x20

	public HudContainerVisibleUpdater(GlobalModel globalModel, UiContainersView uiContainersView, IScreenModel[] additionalScreens) { }

	public override void Update() { }

}

