namespace Epic.OnlineServices.Sessions;

public sealed class ActiveSession : Handle
{

	public ActiveSession() { }

	public ActiveSession(IntPtr innerHandle) { }

	public Result CopyInfo(ref ActiveSessionCopyInfoOptions options, out Nullable<ActiveSessionInfo>& outActiveSessionInfo) { }

	public ProductUserId GetRegisteredPlayerByIndex(ref ActiveSessionGetRegisteredPlayerByIndexOptions options) { }

	public uint GetRegisteredPlayerCount(ref ActiveSessionGetRegisteredPlayerCountOptions options) { }

	public void Release() { }

}

