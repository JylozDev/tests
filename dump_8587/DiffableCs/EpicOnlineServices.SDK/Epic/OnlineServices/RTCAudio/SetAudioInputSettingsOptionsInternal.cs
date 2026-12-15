namespace Epic.OnlineServices.RTCAudio;

internal struct SetAudioInputSettingsOptionsInternal : ISettable<SetAudioInputSettingsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_DeviceId; //Field offset: 0x10
	private float m_Volume; //Field offset: 0x18
	private int m_PlatformAEC; //Field offset: 0x1C

	public override void Dispose() { }

	public override void Set(ref SetAudioInputSettingsOptions other) { }

}

