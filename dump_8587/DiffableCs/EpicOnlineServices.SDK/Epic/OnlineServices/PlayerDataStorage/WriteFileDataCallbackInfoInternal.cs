namespace Epic.OnlineServices.PlayerDataStorage;

internal struct WriteFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileDataCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_Filename; //Field offset: 0x10
	private uint m_DataBufferLengthBytes; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out WriteFileDataCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

