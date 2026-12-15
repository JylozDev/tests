namespace Game.Global.Party.Dialog;

public class PartyManagerSteamFriendsUpdater : IUpdater
{
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly InviteToPartyIntentionModel _inviteIntentionModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly PartyManagerDialogModel _dialogModel; //Field offset: 0x30
	private readonly KeyboardMousePartyManagerDialogView _dialogView; //Field offset: 0x38
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x40
	private readonly Text _hiddenInfoLabel; //Field offset: 0x48
	private readonly List<SteamFriend> _filteredFriends; //Field offset: 0x50
	private readonly VerticalSliceScrollViewUpdater<PartyFriendLineView, SteamFriend> _sliceScrollViewUpdater; //Field offset: 0x58
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Region", "RealmId"})]
	private readonly ValueTuple<String, Int32> _realmKey; //Field offset: 0x60
	private long _pendingPublicId; //Field offset: 0x70
	private int _steamFriendsVersion; //Field offset: 0x78
	private Nullable<Boolean> _isStreamerMode; //Field offset: 0x7C

	public PartyManagerSteamFriendsUpdater(GlobalModel globalModel, PartyManagerDialogModel dialogModel, KeyboardMousePartyManagerDialogView dialogView, IComponentInstantiateContent<PartyFriendLineView> lineContent, Text hiddenInfoLabel, IRegisterDisposable registerDisposable) { }

	private void ClearFriendView(PartyFriendLineView line) { }

	private void Invite(long publicId) { }

	public override void Update() { }

	private void UpdateFriendView(PartyFriendLineView line, SteamFriend friend) { }

	private void UpdateInviteButton(PartyFriendLineView line, long publicId) { }

	private void UpdateRealmFriends() { }

	private void UpdateRealmLabel() { }

	private void UpdateScrollView() { }

}

