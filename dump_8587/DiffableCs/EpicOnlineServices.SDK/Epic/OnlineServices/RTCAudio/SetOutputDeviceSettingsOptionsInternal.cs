namespace Epic.OnlineServices.RTCAudio;

internal struct SetOutputDeviceSettingsOptionsInternal : ISettable<SetOutputDeviceSettingsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RealDeviceId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref SetOutputDeviceSettingsOptions other) { }

}

