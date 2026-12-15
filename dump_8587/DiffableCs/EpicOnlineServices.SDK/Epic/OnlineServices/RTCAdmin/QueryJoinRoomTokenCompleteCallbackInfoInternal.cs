namespace Epic.OnlineServices.RTCAdmin;

internal struct QueryJoinRoomTokenCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryJoinRoomTokenCompleteCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_ClientBaseUrl; //Field offset: 0x18
	private uint m_QueryId; //Field offset: 0x20
	private uint m_TokenCount; //Field offset: 0x24

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out QueryJoinRoomTokenCompleteCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

