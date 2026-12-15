namespace Epic.OnlineServices.UI;

internal struct ReportInputStateOptionsInternal : ISettable<ReportInputStateOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private InputStateButtonFlags m_ButtonDownFlags; //Field offset: 0x4
	private int m_AcceptIsFaceButtonRight; //Field offset: 0x8
	private int m_MouseButtonDown; //Field offset: 0xC
	private uint m_MousePosX; //Field offset: 0x10
	private uint m_MousePosY; //Field offset: 0x14
	private uint m_GamepadIndex; //Field offset: 0x18
	private float m_LeftStickX; //Field offset: 0x1C
	private float m_LeftStickY; //Field offset: 0x20
	private float m_RightStickX; //Field offset: 0x24
	private float m_RightStickY; //Field offset: 0x28
	private float m_LeftTrigger; //Field offset: 0x2C
	private float m_RightTrigger; //Field offset: 0x30

	public override void Dispose() { }

	public override void Set(ref ReportInputStateOptions other) { }

}

