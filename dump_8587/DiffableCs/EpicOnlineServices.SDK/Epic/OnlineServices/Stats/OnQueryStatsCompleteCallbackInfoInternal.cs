namespace Epic.OnlineServices.Stats;

internal struct OnQueryStatsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryStatsCompleteCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_TargetUserId; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out OnQueryStatsCompleteCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

