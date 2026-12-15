namespace Epic.OnlineServices.Sessions;

internal struct SessionModificationSetPermissionLevelOptionsInternal : ISettable<SessionModificationSetPermissionLevelOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private OnlineSessionPermissionLevel m_PermissionLevel; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref SessionModificationSetPermissionLevelOptions other) { }

}

