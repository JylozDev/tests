namespace Epic.OnlineServices.KWS;

internal struct QueryPermissionsOptionsInternal : ISettable<QueryPermissionsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref QueryPermissionsOptions other) { }

}

