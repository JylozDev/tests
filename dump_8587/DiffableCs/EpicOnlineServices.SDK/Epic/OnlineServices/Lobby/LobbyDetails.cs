namespace Epic.OnlineServices.Lobby;

public sealed class LobbyDetails : Handle
{

	public LobbyDetails() { }

	public LobbyDetails(IntPtr innerHandle) { }

	public Result CopyAttributeByIndex(ref LobbyDetailsCopyAttributeByIndexOptions options, out Nullable<Attribute>& outAttribute) { }

	public Result CopyAttributeByKey(ref LobbyDetailsCopyAttributeByKeyOptions options, out Nullable<Attribute>& outAttribute) { }

	public Result CopyInfo(ref LobbyDetailsCopyInfoOptions options, out Nullable<LobbyDetailsInfo>& outLobbyDetailsInfo) { }

	public Result CopyMemberAttributeByIndex(ref LobbyDetailsCopyMemberAttributeByIndexOptions options, out Nullable<Attribute>& outAttribute) { }

	public Result CopyMemberAttributeByKey(ref LobbyDetailsCopyMemberAttributeByKeyOptions options, out Nullable<Attribute>& outAttribute) { }

	public Result CopyMemberInfo(ref LobbyDetailsCopyMemberInfoOptions options, out Nullable<LobbyDetailsMemberInfo>& outLobbyDetailsMemberInfo) { }

	public uint GetAttributeCount(ref LobbyDetailsGetAttributeCountOptions options) { }

	public ProductUserId GetLobbyOwner(ref LobbyDetailsGetLobbyOwnerOptions options) { }

	public uint GetMemberAttributeCount(ref LobbyDetailsGetMemberAttributeCountOptions options) { }

	public ProductUserId GetMemberByIndex(ref LobbyDetailsGetMemberByIndexOptions options) { }

	public uint GetMemberCount(ref LobbyDetailsGetMemberCountOptions options) { }

	public void Release() { }

}

