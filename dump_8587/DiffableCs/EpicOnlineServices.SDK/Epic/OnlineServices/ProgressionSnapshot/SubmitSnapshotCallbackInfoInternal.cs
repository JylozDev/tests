namespace Epic.OnlineServices.ProgressionSnapshot;

internal struct SubmitSnapshotCallbackInfoInternal : ICallbackInfoInternal, IGettable<SubmitSnapshotCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private uint m_SnapshotId; //Field offset: 0x4
	private IntPtr m_ClientData; //Field offset: 0x8

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out SubmitSnapshotCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

