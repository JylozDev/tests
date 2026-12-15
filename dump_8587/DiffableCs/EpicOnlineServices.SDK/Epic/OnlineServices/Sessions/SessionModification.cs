namespace Epic.OnlineServices.Sessions;

public sealed class SessionModification : Handle
{

	public SessionModification() { }

	public SessionModification(IntPtr innerHandle) { }

	public Result AddAttribute(ref SessionModificationAddAttributeOptions options) { }

	public void Release() { }

	public Result RemoveAttribute(ref SessionModificationRemoveAttributeOptions options) { }

	public Result SetAllowedPlatformIds(ref SessionModificationSetAllowedPlatformIdsOptions options) { }

	public Result SetBucketId(ref SessionModificationSetBucketIdOptions options) { }

	public Result SetHostAddress(ref SessionModificationSetHostAddressOptions options) { }

	public Result SetInvitesAllowed(ref SessionModificationSetInvitesAllowedOptions options) { }

	public Result SetJoinInProgressAllowed(ref SessionModificationSetJoinInProgressAllowedOptions options) { }

	public Result SetMaxPlayers(ref SessionModificationSetMaxPlayersOptions options) { }

	public Result SetPermissionLevel(ref SessionModificationSetPermissionLevelOptions options) { }

}

