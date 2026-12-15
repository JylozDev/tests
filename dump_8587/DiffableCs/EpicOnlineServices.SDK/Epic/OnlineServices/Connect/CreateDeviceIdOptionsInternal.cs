namespace Epic.OnlineServices.Connect;

internal struct CreateDeviceIdOptionsInternal : ISettable<CreateDeviceIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_DeviceModel; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref CreateDeviceIdOptions other) { }

}

