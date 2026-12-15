namespace Epic.OnlineServices.UI;

internal struct RectInternal : ISettable<Rect>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private int m_X; //Field offset: 0x4
	private int m_Y; //Field offset: 0x8
	private uint m_Width; //Field offset: 0xC
	private uint m_Height; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref Rect other) { }

}

