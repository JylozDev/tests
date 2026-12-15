namespace Epic.OnlineServices.Presence;

internal struct DataRecordInternal : IGettable<DataRecord>, ISettable<DataRecord>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Key; //Field offset: 0x8
	private IntPtr m_Value; //Field offset: 0x10

	public override void Dispose() { }

	public override void Get(out DataRecord other) { }

	public override void Set(ref DataRecord other) { }

}

