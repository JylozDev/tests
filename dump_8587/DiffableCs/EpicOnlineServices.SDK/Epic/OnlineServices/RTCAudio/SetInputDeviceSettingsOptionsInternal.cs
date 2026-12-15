namespace Epic.OnlineServices.RTCAudio;

internal struct SetInputDeviceSettingsOptionsInternal : ISettable<SetInputDeviceSettingsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RealDeviceId; //Field offset: 0x10
	private int m_PlatformAEC; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref SetInputDeviceSettingsOptions other) { }

}

