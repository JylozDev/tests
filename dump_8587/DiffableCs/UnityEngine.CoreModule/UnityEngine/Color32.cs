namespace UnityEngine;

[DefaultMember("Item")]
[UsedByNativeCode]
public struct Color32 : IEquatable<Color32>, IFormattable
{
	[Ignore(DoesNotContributeToSize = True)]
	private int rgba; //Field offset: 0x0
	public byte r; //Field offset: 0x0
	public byte g; //Field offset: 0x1
	public byte b; //Field offset: 0x2
	public byte a; //Field offset: 0x3

	public byte Item
	{
		[IsReadOnly]
		 get { } //Length: 204
	}

	public Color32(byte r, byte g, byte b, byte a) { }

	[IsReadOnly]
	public virtual bool Equals(object other) { }

	[IsReadOnly]
	public override bool Equals(Color32 other) { }

	[IsReadOnly]
	public bool Equals(in Color32 other) { }

	[IsReadOnly]
	public byte get_Item(int index) { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Color32 op_Implicit(Color c) { }

	public static Color op_Implicit(Color32 c) { }

	[IsReadOnly]
	public virtual string ToString() { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

