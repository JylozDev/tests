namespace Epic.OnlineServices.PlayerDataStorage;

internal struct QueryFileOptionsInternal : ISettable<QueryFileOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_Filename; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref QueryFileOptions other) { }

}

