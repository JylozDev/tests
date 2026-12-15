namespace Epic.OnlineServices.Ecom;

internal struct KeyImageInfoInternal : IGettable<KeyImageInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Type; //Field offset: 0x8
	private IntPtr m_Url; //Field offset: 0x10
	private uint m_Width; //Field offset: 0x18
	private uint m_Height; //Field offset: 0x1C

	public override void Get(out KeyImageInfo other) { }

}

