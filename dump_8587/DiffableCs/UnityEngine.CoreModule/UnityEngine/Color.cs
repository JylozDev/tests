namespace UnityEngine;

[DefaultMember("Item")]
[NativeClass("ColorRGBAf")]
[NativeHeader("Runtime/Math/Color.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct Color : IEquatable<Color>, IFormattable
{
	public float r; //Field offset: 0x0
	public float g; //Field offset: 0x4
	public float b; //Field offset: 0x8
	public float a; //Field offset: 0xC

	public static Color black
	{
		 get { } //Length: 19
	}

	public static Color blue
	{
		 get { } //Length: 23
	}

	public static Color blueViolet
	{
		 get { } //Length: 31
	}

	public static Color cadetBlue
	{
		 get { } //Length: 31
	}

	public static Color chartreuse
	{
		 get { } //Length: 25
	}

	public static Color clear
	{
		 get { } //Length: 13
	}

	public static Color cyan
	{
		 get { } //Length: 31
	}

	public static Color darkOliveGreen
	{
		 get { } //Length: 31
	}

	public static Color darkRed
	{
		 get { } //Length: 23
	}

	public Color gamma
	{
		[IsReadOnly]
		 get { } //Length: 91
	}

	public static Color gray
	{
		 get { } //Length: 15
	}

	public static Color gray5
	{
		 get { } //Length: 31
	}

	public float grayscale
	{
		[IsReadOnly]
		 get { } //Length: 47
	}

	public static Color green
	{
		 get { } //Length: 23
	}

	public static Color greenYellow
	{
		 get { } //Length: 31
	}

	public static Color grey
	{
		 get { } //Length: 15
	}

	public Color linear
	{
		[IsReadOnly]
		 get { } //Length: 91
	}

	public static Color magenta
	{
		 get { } //Length: 25
	}

	public float maxColorComponent
	{
		[IsReadOnly]
		 get { } //Length: 17
	}

	public static Color orange
	{
		 get { } //Length: 25
	}

	public static Color red
	{
		 get { } //Length: 23
	}

	public static Color white
	{
		 get { } //Length: 31
	}

	public static Color yellow
	{
		 get { } //Length: 31
	}

	public Color(float r, float g, float b, float a) { }

	public Color(float r, float g, float b) { }

	[IsReadOnly]
	public virtual bool Equals(object other) { }

	[IsReadOnly]
	public override bool Equals(Color other) { }

	[IsReadOnly]
	public bool Equals(in Color other) { }

	public static Color get_black() { }

	public static Color get_blue() { }

	public static Color get_blueViolet() { }

	public static Color get_cadetBlue() { }

	public static Color get_chartreuse() { }

	public static Color get_clear() { }

	public static Color get_cyan() { }

	public static Color get_darkOliveGreen() { }

	public static Color get_darkRed() { }

	[IsReadOnly]
	public Color get_gamma() { }

	public static Color get_gray() { }

	public static Color get_gray5() { }

	[IsReadOnly]
	public float get_grayscale() { }

	public static Color get_green() { }

	public static Color get_greenYellow() { }

	public static Color get_grey() { }

	[IsReadOnly]
	public Color get_linear() { }

	public static Color get_magenta() { }

	[IsReadOnly]
	public float get_maxColorComponent() { }

	public static Color get_orange() { }

	public static Color get_red() { }

	public static Color get_white() { }

	public static Color get_yellow() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Color Lerp(Color a, Color b, float t) { }

	public static Color LerpUnclamped(Color a, Color b, float t) { }

	public static Color op_Addition(Color a, Color b) { }

	public static Color op_Division(Color a, float b) { }

	public static bool op_Equality(Color lhs, Color rhs) { }

	public static Vector4 op_Implicit(Color c) { }

	public static Color op_Implicit(Vector4 v) { }

	public static bool op_Inequality(Color lhs, Color rhs) { }

	public static Color op_Multiply(Color a, Color b) { }

	public static Color op_Multiply(Color a, float b) { }

	public static Color op_Multiply(float b, Color a) { }

	public static Color op_Subtraction(Color a, Color b) { }

	[IsReadOnly]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal Color RGBMultiplied(float multiplier) { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[IsReadOnly]
	public virtual string ToString() { }

}

