namespace Tripolygon.UModeler.UI.Data;

public struct Thickness : IEquatable<Thickness>
{
	public static readonly Thickness Empty; //Field offset: 0x0
	private float left; //Field offset: 0x0
	private float top; //Field offset: 0x4
	private float right; //Field offset: 0x8
	private float bottom; //Field offset: 0xC

	public float Bottom
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float Horizontal
	{
		 get { } //Length: 10
	}

	public float Left
	{
		 get { } //Length: 523
		 set { } //Length: 5
	}

	public float Right
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float Top
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float Vertical
	{
		 get { } //Length: 11
	}

	private static Thickness() { }

	public Thickness(Single[] values) { }

	public Thickness(float length) { }

	public Thickness(float left, float top, float right, float bottom) { }

	public virtual bool Equals(object obj) { }

	public float get_Bottom() { }

	public float get_Horizontal() { }

	public float get_Left() { }

	public float get_Right() { }

	public float get_Top() { }

	public float get_Vertical() { }

	public virtual int GetHashCode() { }

	public static Thickness op_Addition(Thickness thickness1, Thickness thickness2) { }

	public static Rect op_Addition(Rect rect, Thickness thickness) { }

	public static Thickness op_Division(Thickness thickness, float value) { }

	public static bool op_Equality(Thickness pt1, Thickness pt2) { }

	public static Single[] op_Explicit(Thickness thickness) { }

	public static Thickness op_Explicit(Single[] values) { }

	public static RectOffset op_Implicit(Thickness thickness) { }

	public static Thickness op_Implicit(RectOffset rectOffset) { }

	public static Vector2 op_Implicit(Thickness thickness) { }

	public static bool op_Inequality(Thickness pt1, Thickness pt2) { }

	public static Thickness op_Multiply(Thickness thickness, float value) { }

	public static Thickness op_Subtraction(Thickness thickness1, Thickness thickness2) { }

	public static Rect op_Subtraction(Rect rect, Thickness thickness) { }

	public void set_Bottom(float value) { }

	public void set_Left(float value) { }

	public void set_Right(float value) { }

	public void set_Top(float value) { }

	private override bool System.IEquatable<Tripolygon.UModeler.UI.Data.Thickness>.Equals(Thickness other) { }

	public virtual string ToString() { }

}

