namespace Game.Global;

public class SwitchRealmRefreshButtonRequestingStatusUpdater : IUpdater
{
	private readonly LoadingView _loadingView; //Field offset: 0x10
	private readonly CompositeButtonView _refreshButton; //Field offset: 0x18
	private readonly SwitchRealmDialogModel _dialog; //Field offset: 0x20
	private Nullable<Boolean> _isRequestingRefreshRealms; //Field offset: 0x28

	public SwitchRealmRefreshButtonRequestingStatusUpdater(LoadingView loadingView, CompositeButtonView refreshButton, SwitchRealmDialogModel dialog) { }

	public override void Update() { }

}

