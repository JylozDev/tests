namespace Game.Battle.Ui.ResourceNotification;

public class ResourcePopupContainerUpdater : IUpdater
{
	private readonly ScreenOpenChecker _screensToTopChecker; //Field offset: 0x10
	private readonly Transform _container; //Field offset: 0x18
	private readonly RectTransform _hudContainer; //Field offset: 0x20
	private readonly RectTransform _topHudContainer; //Field offset: 0x28
	private bool _isOnTop; //Field offset: 0x30

	public ResourcePopupContainerUpdater(Transform container, UiContainersView uiContainersView, RouletteDialogModel rouletteDialogModel, SkinCenterDialogModel skinCenterDialogModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

