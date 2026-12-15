namespace Game.Global;

public class SwitchRealmFriendsUpdater : IUpdater
{
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x10
	private readonly SwitchRealmDialogView _view; //Field offset: 0x18
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x20
	private readonly string _region; //Field offset: 0x28
	private int _friendsVersion; //Field offset: 0x30

	public SwitchRealmFriendsUpdater(SwitchRealmDialogModel switchRealmDialog, SwitchRealmDialogView view, ISteamAdapter steamAdapter, string region) { }

	private bool HasFriendsInRegion() { }

	public override void Update() { }

	private void UpdateFilterToggle(bool hasFriendsInRegion) { }

	private void UpdateStateGroup(bool hasFriendsInRegion) { }

}

