namespace Epic.OnlineServices.RTC;

internal struct SetSettingOptionsInternal : ISettable<SetSettingOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SettingName; //Field offset: 0x8
	private IntPtr m_SettingValue; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref SetSettingOptions other) { }

}

