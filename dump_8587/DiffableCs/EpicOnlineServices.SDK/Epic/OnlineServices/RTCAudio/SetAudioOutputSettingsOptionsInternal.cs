namespace Epic.OnlineServices.RTCAudio;

internal struct SetAudioOutputSettingsOptionsInternal : ISettable<SetAudioOutputSettingsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_DeviceId; //Field offset: 0x10
	private float m_Volume; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref SetAudioOutputSettingsOptions other) { }

}

