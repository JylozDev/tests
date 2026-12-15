namespace Epic.OnlineServices.Sessions;

public sealed class SessionDetails : Handle
{

	public SessionDetails() { }

	public SessionDetails(IntPtr innerHandle) { }

	public Result CopyInfo(ref SessionDetailsCopyInfoOptions options, out Nullable<SessionDetailsInfo>& outSessionInfo) { }

	public Result CopySessionAttributeByIndex(ref SessionDetailsCopySessionAttributeByIndexOptions options, out Nullable<SessionDetailsAttribute>& outSessionAttribute) { }

	public Result CopySessionAttributeByKey(ref SessionDetailsCopySessionAttributeByKeyOptions options, out Nullable<SessionDetailsAttribute>& outSessionAttribute) { }

	public uint GetSessionAttributeCount(ref SessionDetailsGetSessionAttributeCountOptions options) { }

	public void Release() { }

}

