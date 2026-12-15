namespace UnityEngine.UIElements;

public struct StyleInt : IStyleValue<Int32>, IEquatable<StyleInt>
{
	[SerializeField]
	private int m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x4

	public override StyleKeyword keyword
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public override int value
	{
		 get { } //Length: 12
		 set { } //Length: 10
	}

	public StyleInt(int v) { }

	public StyleInt(StyleKeyword keyword) { }

	internal StyleInt(int v, StyleKeyword keyword) { }

	public override bool Equals(StyleInt other) { }

	public virtual bool Equals(object obj) { }

	public override StyleKeyword get_keyword() { }

	public override int get_value() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(StyleInt lhs, StyleInt rhs) { }

	public static StyleInt op_Implicit(StyleKeyword keyword) { }

	public static StyleInt op_Implicit(int v) { }

	public override void set_keyword(StyleKeyword value) { }

	public override void set_value(int value) { }

	public virtual string ToString() { }

}

