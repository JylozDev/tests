namespace Epic.OnlineServices.ProgressionSnapshot;

internal struct AddProgressionOptionsInternal : ISettable<AddProgressionOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_SnapshotId; //Field offset: 0x4
	private IntPtr m_Key; //Field offset: 0x8
	private IntPtr m_Value; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref AddProgressionOptions other) { }

}

