namespace Epic.OnlineServices.Lobby;

public sealed class LobbyModification : Handle
{

	public LobbyModification() { }

	public LobbyModification(IntPtr innerHandle) { }

	public Result AddAttribute(ref LobbyModificationAddAttributeOptions options) { }

	public Result AddMemberAttribute(ref LobbyModificationAddMemberAttributeOptions options) { }

	public void Release() { }

	public Result RemoveAttribute(ref LobbyModificationRemoveAttributeOptions options) { }

	public Result RemoveMemberAttribute(ref LobbyModificationRemoveMemberAttributeOptions options) { }

	public Result SetAllowedPlatformIds(ref LobbyModificationSetAllowedPlatformIdsOptions options) { }

	public Result SetBucketId(ref LobbyModificationSetBucketIdOptions options) { }

	public Result SetInvitesAllowed(ref LobbyModificationSetInvitesAllowedOptions options) { }

	public Result SetMaxMembers(ref LobbyModificationSetMaxMembersOptions options) { }

	public Result SetPermissionLevel(ref LobbyModificationSetPermissionLevelOptions options) { }

}

