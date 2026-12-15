namespace Game.Global;

public class SwitchRealmFriendsTooltipInputUpdater : IUpdater
{
	private readonly SwitchRealmFriendsTooltipModel _friendsTooltip; //Field offset: 0x10
	private readonly PointerItemsModel<SteamFriend> _friendTooltipItems; //Field offset: 0x18
	private readonly PointerItemsModel<List`1<SteamFriend>> _moreFriendsTooltipItems; //Field offset: 0x20
	private readonly SliceScrollView _scrollView; //Field offset: 0x28
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x30
	private int _friendsVersion; //Field offset: 0x38

	public SwitchRealmFriendsTooltipInputUpdater(SwitchRealmDialogModel switchRealmDialog, PointerItemsModel<SteamFriend> friendTooltipItems, PointerItemsModel<List`1<SteamFriend>> moreFriendsTooltipItems, SliceScrollView scrollView, ISteamAdapter steamAdapter) { }

	private void CloseTooltip() { }

	private static bool IsTriggered(PointerButtonView button) { }

	public override void Update() { }

}

