namespace Epic.OnlineServices.PlayerDataStorage;

internal struct FileTransferProgressCallbackInfoInternal : ICallbackInfoInternal, IGettable<FileTransferProgressCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_Filename; //Field offset: 0x10
	private uint m_BytesTransferred; //Field offset: 0x18
	private uint m_TotalFileSizeBytes; //Field offset: 0x1C

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out FileTransferProgressCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

