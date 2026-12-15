namespace Epic.OnlineServices.ProgressionSnapshot;

internal struct SubmitSnapshotOptionsInternal : ISettable<SubmitSnapshotOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_SnapshotId; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref SubmitSnapshotOptions other) { }

}

