namespace Epic.OnlineServices.Connect;

internal struct IdTokenInternal : IGettable<IdToken>, ISettable<IdToken>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ProductUserId; //Field offset: 0x8
	private IntPtr m_JsonWebToken; //Field offset: 0x10

	public override void Dispose() { }

	public override void Get(out IdToken other) { }

	public override void Set(ref IdToken other) { }

}

