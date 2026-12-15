namespace UnityEngine;

[RequiredByNativeCode]
public struct Resolution : IEquatable<Resolution>
{
	private int m_Width; //Field offset: 0x0
	private int m_Height; //Field offset: 0x4
	private RefreshRate m_RefreshRate; //Field offset: 0x8

	public int height
	{
		 get { } //Length: 6
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Resolution.refreshRate is obsolete. Use refreshRateRatio instead.", False)]
	public int refreshRate
	{
		 get { } //Length: 278
	}

	public RefreshRate refreshRateRatio
	{
		 get { } //Length: 7
	}

	public int width
	{
		 get { } //Length: 5
	}

	public override bool Equals(Resolution other) { }

	public virtual bool Equals(object obj) { }

	public int get_height() { }

	public int get_refreshRate() { }

	public RefreshRate get_refreshRateRatio() { }

	public int get_width() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

