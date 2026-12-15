namespace Epic.OnlineServices.RTC;

internal struct RoomStatisticsUpdatedInfoInternal : ICallbackInfoInternal, IGettable<RoomStatisticsUpdatedInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_Statistic; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out RoomStatisticsUpdatedInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

