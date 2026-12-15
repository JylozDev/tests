namespace Game.Global;

public class SwitchRealmFriendsViewUpdater : UpdaterPoolItem, IUpdater
{
	private static readonly List<SteamFriend> _emptyFriends; //Field offset: 0x0
	private ISteamAdapter _steamAdapter; //Field offset: 0x20
	private PointerItemsModel<SteamFriend> _friendTooltipItems; //Field offset: 0x28
	private PointerItemsModel<List`1<SteamFriend>> _moreFriendsTooltipItems; //Field offset: 0x30
	private RealmEntry _realm; //Field offset: 0x38
	private SwitchRealmFriendsView _view; //Field offset: 0x40
	private int _friendsVersion; //Field offset: 0x48

	private static SwitchRealmFriendsViewUpdater() { }

	public SwitchRealmFriendsViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SwitchRealmFriendsViewUpdater Init(ISteamAdapter steamAdapter, PointerItemsModel<SteamFriend> friendTooltipItems, PointerItemsModel<List`1<SteamFriend>> moreFriendsTooltipItems, RealmEntry realm, SwitchRealmFriendsView view) { }

	protected virtual void OnUpdate() { }

	private void UpdateFriends(List<SteamFriend> friends) { }

}

