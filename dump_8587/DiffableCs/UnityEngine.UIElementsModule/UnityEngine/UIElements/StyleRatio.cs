namespace UnityEngine.UIElements;

public struct StyleRatio : IStyleValue<Ratio>, IEquatable<StyleRatio>
{
	private Ratio m_Value; //Field offset: 0x0
	private StyleKeyword m_Keyword; //Field offset: 0x4

	public override StyleKeyword keyword
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	public override Ratio value
	{
		 get { } //Length: 16
		 set { } //Length: 10
	}

	public StyleRatio(Ratio value) { }

	public StyleRatio(StyleKeyword keyword) { }

	internal StyleRatio(Ratio value, StyleKeyword keyword) { }

	public static StyleRatio Auto() { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(StyleRatio other) { }

	public override StyleKeyword get_keyword() { }

	public override Ratio get_value() { }

	public virtual int GetHashCode() { }

	internal bool IsAuto() { }

	public static bool op_Equality(StyleRatio lhs, StyleRatio rhs) { }

	public static StyleRatio op_Implicit(Ratio value) { }

	public static Ratio op_Implicit(StyleRatio value) { }

	public static StyleRatio op_Implicit(StyleKeyword value) { }

	public static StyleRatio op_Implicit(float value) { }

	public override void set_keyword(StyleKeyword value) { }

	public override void set_value(Ratio value) { }

	public virtual string ToString() { }

}

