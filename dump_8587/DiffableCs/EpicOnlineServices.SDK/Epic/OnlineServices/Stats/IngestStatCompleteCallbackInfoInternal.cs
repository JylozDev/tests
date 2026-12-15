namespace Epic.OnlineServices.Stats;

internal struct IngestStatCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<IngestStatCompleteCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_TargetUserId; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out IngestStatCompleteCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

