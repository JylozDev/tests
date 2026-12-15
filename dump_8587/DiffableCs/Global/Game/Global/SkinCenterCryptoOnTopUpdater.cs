namespace Game.Global;

public class SkinCenterCryptoOnTopUpdater : IUpdater
{
	private readonly Transform _view; //Field offset: 0x10
	private readonly Transform _parentContainer; //Field offset: 0x18
	private readonly RectTransform _systemDialogContainer; //Field offset: 0x20
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x28
	private readonly ScreenOpenChecker _checker; //Field offset: 0x30
	private int _siblingIndex; //Field offset: 0x38
	private bool _wasOnTop; //Field offset: 0x3C

	public SkinCenterCryptoOnTopUpdater(GlobalModel globalModel, MoneyView view, UiContainersView uiContainersView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0() { }

	private void SetOnTop(bool onTop) { }

	public override void Update() { }

}

