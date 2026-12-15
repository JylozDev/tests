namespace UnityEngine;

[UsedByNativeCode]
public struct BoundsInt : IEquatable<BoundsInt>, IFormattable
{
	private Vector3Int m_Position; //Field offset: 0x0
	private Vector3Int m_Size; //Field offset: 0xC

	public Vector3Int position
	{
		[IsReadOnly]
		 get { } //Length: 18
		 set { } //Length: 9314
	}

	public Vector3Int size
	{
		[IsReadOnly]
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public BoundsInt(Vector3Int position, Vector3Int size) { }

	[IsReadOnly]
	public virtual bool Equals(object other) { }

	[IsReadOnly]
	public override bool Equals(BoundsInt other) { }

	[IsReadOnly]
	public bool Equals(in BoundsInt other) { }

	[IsReadOnly]
	public Vector3Int get_position() { }

	[IsReadOnly]
	public Vector3Int get_size() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public void set_position(Vector3Int value) { }

	public void set_size(Vector3Int value) { }

	[IsReadOnly]
	public virtual string ToString() { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

