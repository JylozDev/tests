namespace Epic.OnlineServices.RTCData;

internal struct DataReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<DataReceivedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private uint m_DataLengthBytes; //Field offset: 0x18
	private IntPtr m_Data; //Field offset: 0x20
	private IntPtr m_ParticipantId; //Field offset: 0x28

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out DataReceivedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

