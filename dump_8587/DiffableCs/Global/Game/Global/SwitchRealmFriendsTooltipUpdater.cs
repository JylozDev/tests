namespace Game.Global;

public class SwitchRealmFriendsTooltipUpdater : IUpdater
{
	private static readonly TooltipPositionSettings _positionSettings; //Field offset: 0x0
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x10
	private readonly SwitchRealmFriendsTooltipModel _tooltipModel; //Field offset: 0x18
	private readonly SwitchRealmFriendsTooltipView _tooltipView; //Field offset: 0x20
	private readonly IComponentInstantiateContent<SwitchRealmFriendsTooltipLineView> _tooltipLineContent; //Field offset: 0x28
	private readonly SwitchRealmViewDescription _switchRealmViewDescription; //Field offset: 0x30
	private readonly List<IDisposableContent`1<SwitchRealmFriendsTooltipLineView>> _linesContent; //Field offset: 0x38
	private int _version; //Field offset: 0x40
	private bool _isOpened; //Field offset: 0x44

	private static SwitchRealmFriendsTooltipUpdater() { }

	public SwitchRealmFriendsTooltipUpdater(SwitchRealmFriendsTooltipModel tooltipModel, GlobalUISoundModel uiSoundModel, SwitchRealmFriendsTooltipView tooltipView, IComponentInstantiateContent<SwitchRealmFriendsTooltipLineView> tooltipLineContent, SwitchRealmViewDescription switchRealmViewDescription, IRegisterDisposable disposable) { }

	private void AddLine(SteamFriend friend) { }

	private void ClearLines() { }

	private void PopulateLines() { }

	public override void Update() { }

	private void UpdatePosition() { }

}

