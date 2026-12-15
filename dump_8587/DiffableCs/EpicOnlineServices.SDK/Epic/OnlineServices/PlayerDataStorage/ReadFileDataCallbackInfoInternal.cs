namespace Epic.OnlineServices.PlayerDataStorage;

internal struct ReadFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileDataCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_Filename; //Field offset: 0x10
	private uint m_TotalFileSizeBytes; //Field offset: 0x18
	private int m_IsLastChunk; //Field offset: 0x1C
	private uint m_DataChunkLengthBytes; //Field offset: 0x20
	private IntPtr m_DataChunk; //Field offset: 0x28

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out ReadFileDataCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

