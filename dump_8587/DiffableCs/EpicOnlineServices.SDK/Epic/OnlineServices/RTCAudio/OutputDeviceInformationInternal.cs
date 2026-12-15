namespace Epic.OnlineServices.RTCAudio;

internal struct OutputDeviceInformationInternal : IGettable<OutputDeviceInformation>
{
	private int m_ApiVersion; //Field offset: 0x0
	private int m_DefaultDevice; //Field offset: 0x4
	private IntPtr m_DeviceId; //Field offset: 0x8
	private IntPtr m_DeviceName; //Field offset: 0x10

	public override void Get(out OutputDeviceInformation other) { }

}

