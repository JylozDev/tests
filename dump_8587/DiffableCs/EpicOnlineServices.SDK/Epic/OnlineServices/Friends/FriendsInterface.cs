namespace Epic.OnlineServices.Friends;

public sealed class FriendsInterface : Handle
{
	public const int ACCEPTINVITE_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYBLOCKEDUSERSUPDATE_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYFRIENDSUPDATE_API_LATEST = 1; //Field offset: 0x0
	public const int GETBLOCKEDUSERATINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int GETBLOCKEDUSERSCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETFRIENDATINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int GETFRIENDSCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETSTATUS_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYFRIENDS_API_LATEST = 1; //Field offset: 0x0
	public const int REJECTINVITE_API_LATEST = 1; //Field offset: 0x0
	public const int SENDINVITE_API_LATEST = 1; //Field offset: 0x0

	public FriendsInterface() { }

	public FriendsInterface(IntPtr innerHandle) { }

	public void AcceptInvite(ref AcceptInviteOptions options, object clientData, OnAcceptInviteCallback completionDelegate) { }

	public ulong AddNotifyBlockedUsersUpdate(ref AddNotifyBlockedUsersUpdateOptions options, object clientData, OnBlockedUsersUpdateCallback blockedUsersUpdateHandler) { }

	public ulong AddNotifyFriendsUpdate(ref AddNotifyFriendsUpdateOptions options, object clientData, OnFriendsUpdateCallback friendsUpdateHandler) { }

	public EpicAccountId GetBlockedUserAtIndex(ref GetBlockedUserAtIndexOptions options) { }

	public int GetBlockedUsersCount(ref GetBlockedUsersCountOptions options) { }

	public EpicAccountId GetFriendAtIndex(ref GetFriendAtIndexOptions options) { }

	public int GetFriendsCount(ref GetFriendsCountOptions options) { }

	public FriendsStatus GetStatus(ref GetStatusOptions options) { }

	public void QueryFriends(ref QueryFriendsOptions options, object clientData, OnQueryFriendsCallback completionDelegate) { }

	public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate) { }

	public void RemoveNotifyBlockedUsersUpdate(ulong notificationId) { }

	public void RemoveNotifyFriendsUpdate(ulong notificationId) { }

	public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate) { }

}

