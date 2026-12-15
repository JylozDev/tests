namespace UnityEngine.UIElements;

public struct StyleTextAutoSize : IStyleValue<TextAutoSize>, IEquatable<StyleTextAutoSize>
{
	private StyleKeyword m_Keyword; //Field offset: 0x0
	private TextAutoSize m_Value; //Field offset: 0x4

	public override StyleKeyword keyword
	{
		 get { } //Length: 5
		 set { } //Length: 3
	}

	public override TextAutoSize value
	{
		 get { } //Length: 37
		 set { } //Length: 20
	}

	public StyleTextAutoSize(TextAutoSize v) { }

	public StyleTextAutoSize(StyleKeyword keyword) { }

	internal StyleTextAutoSize(TextAutoSize v, StyleKeyword keyword) { }

	public override bool Equals(StyleTextAutoSize other) { }

	public virtual bool Equals(object obj) { }

	public override StyleKeyword get_keyword() { }

	public override TextAutoSize get_value() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(StyleTextAutoSize lhs, StyleTextAutoSize rhs) { }

	public static StyleTextAutoSize op_Implicit(StyleKeyword keyword) { }

	public static StyleTextAutoSize op_Implicit(TextAutoSize v) { }

	public override void set_keyword(StyleKeyword value) { }

	public override void set_value(TextAutoSize value) { }

	public virtual string ToString() { }

}

