namespace Epic.OnlineServices.RTCAdmin;

public sealed class RTCAdminInterface : Handle
{
	public const int COPYUSERTOKENBYINDEX_API_LATEST = 2; //Field offset: 0x0
	public const int COPYUSERTOKENBYUSERID_API_LATEST = 2; //Field offset: 0x0
	public const int KICK_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYJOINROOMTOKEN_API_LATEST = 3; //Field offset: 0x0
	public const int SETPARTICIPANTHARDMUTE_API_LATEST = 1; //Field offset: 0x0
	public const int USERTOKEN_API_LATEST = 1; //Field offset: 0x0

	public RTCAdminInterface() { }

	public RTCAdminInterface(IntPtr innerHandle) { }

	public Result CopyUserTokenByIndex(ref CopyUserTokenByIndexOptions options, out Nullable<UserToken>& outUserToken) { }

	public Result CopyUserTokenByUserId(ref CopyUserTokenByUserIdOptions options, out Nullable<UserToken>& outUserToken) { }

	public void Kick(ref KickOptions options, object clientData, OnKickCompleteCallback completionDelegate) { }

	public void QueryJoinRoomToken(ref QueryJoinRoomTokenOptions options, object clientData, OnQueryJoinRoomTokenCompleteCallback completionDelegate) { }

	public void SetParticipantHardMute(ref SetParticipantHardMuteOptions options, object clientData, OnSetParticipantHardMuteCompleteCallback completionDelegate) { }

}

