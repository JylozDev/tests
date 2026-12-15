namespace UnityEngine;

public struct Ray2D : IFormattable
{
	private Vector2 m_Origin; //Field offset: 0x0
	private Vector2 m_Direction; //Field offset: 0x8

	public Vector2 direction
	{
		[IsReadOnly]
		 get { } //Length: 19
	}

	public Vector2 origin
	{
		[IsReadOnly]
		 get { } //Length: 18
	}

	[IsReadOnly]
	public Vector2 get_direction() { }

	[IsReadOnly]
	public Vector2 get_origin() { }

	[IsReadOnly]
	public virtual string ToString() { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

