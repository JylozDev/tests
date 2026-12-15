namespace Epic.OnlineServices.UI;

internal struct ConfigureOnScreenKeyboardOptionsInternal : ISettable<ConfigureOnScreenKeyboardOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private OnScreenKeyboardBehavior m_Behavior; //Field offset: 0x4
	private int m_IsDeviceChecksEnabled; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref ConfigureOnScreenKeyboardOptions other) { }

}

