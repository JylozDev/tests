namespace Epic.OnlineServices.Connect;

internal struct TransferDeviceIdAccountOptionsInternal : ISettable<TransferDeviceIdAccountOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PrimaryLocalUserId; //Field offset: 0x8
	private IntPtr m_LocalDeviceUserId; //Field offset: 0x10
	private IntPtr m_ProductUserIdToPreserve; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref TransferDeviceIdAccountOptions other) { }

}

