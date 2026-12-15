namespace Epic.OnlineServices.Leaderboards;

internal struct OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardDefinitionsCompleteCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out OnQueryLeaderboardDefinitionsCompleteCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

