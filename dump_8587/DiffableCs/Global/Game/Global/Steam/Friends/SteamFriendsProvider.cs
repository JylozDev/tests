namespace Game.Global.Steam.Friends;

public class SteamFriendsProvider : IUpdater, IDisposable
{
	private readonly SteamModel _model; //Field offset: 0x10
	private readonly Dictionary<UInt64, SteamFriend> _friends; //Field offset: 0x18
	private readonly Queue<SteamFriend> _pendingAvatars; //Field offset: 0x20
	private Callback<FriendRichPresenceUpdate_t> _friendRichPresenceUpdate; //Field offset: 0x28
	private Callback<PersonaStateChange_t> _personaStateChange; //Field offset: 0x30
	private bool _isInitialized; //Field offset: 0x38
	private bool _isDirty; //Field offset: 0x39

	public SteamFriendsProvider(SteamModel model) { }

	private void ClearDirtyFlag() { }

	private static Texture2D CreateAvatar(int handle) { }

	private SteamFriend CreateOrUpdateFriend(CSteamID friendId) { }

	public override void Dispose() { }

	private bool IsFriendPlayingCurrentGame(CSteamID friendId) { }

	private void OnFriendRichPresenceUpdate(FriendRichPresenceUpdate_t pCallback) { }

	private void OnPersonaStateChange(PersonaStateChange_t pCallback) { }

	private void Reinitialize() { }

	public override void Update() { }

	private void UpdateAvatars() { }

	private static void UpdateFriendPresence(SteamFriend friend, CSteamID friendId) { }

	private void UpdateFriends() { }

}

