namespace Epic.OnlineServices.RTC;

internal struct LeaveRoomOptionsInternal : ISettable<LeaveRoomOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref LeaveRoomOptions other) { }

}

