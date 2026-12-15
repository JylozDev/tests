namespace Game.Battle.EntityModel.Player;

public class PlayerDamageToCharacterPopupViewUpdater : IUpdater
{
	private readonly Camera _camera; //Field offset: 0x10
	private readonly RectTransform _popupParent; //Field offset: 0x18
	private readonly RectTransform _rectCanvas; //Field offset: 0x20
	private readonly IComponentInstantiateContent<DamagePopupView> _template; //Field offset: 0x28
	private readonly TimeModel _time; //Field offset: 0x30
	private readonly PopupDamageModel _popupDamageModel; //Field offset: 0x38
	private readonly LocalizedString _immuneShotLocalized; //Field offset: 0x40
	private readonly Dictionary<Int32, IDisposableContent`1<DamagePopupView>> _activePopups; //Field offset: 0x48

	public PlayerDamageToCharacterPopupViewUpdater(Camera camera, RectTransform popupParent, RectTransform rootCanvas, IComponentInstantiateContent<DamagePopupView> template, IRegisterDisposable registerDisposable, TimeModel time, PopupDamageModel popupDamageModel, HudLocalization hudLocalization) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

}

