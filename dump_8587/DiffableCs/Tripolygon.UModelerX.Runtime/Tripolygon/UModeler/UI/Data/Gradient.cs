namespace Tripolygon.UModeler.UI.Data;

[TypeConverter]
public struct Gradient : IEquatable<Gradient>
{
	[CompilerGenerated]
	private static readonly Gradient <Empty>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private GradientColorKey[] <colorKeys>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private GradientAlphaKey[] <alphaKeys>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private GradientMode <mode>k__BackingField; //Field offset: 0x10

	public GradientAlphaKey[] alphaKeys
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public GradientColorKey[] colorKeys
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public static Gradient Empty
	{
		[CompilerGenerated]
		 get { } //Length: 100
	}

	public GradientMode mode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private static Gradient() { }

	public override bool Equals(Gradient other) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[IsReadOnly]
	public GradientAlphaKey[] get_alphaKeys() { }

	[CompilerGenerated]
	[IsReadOnly]
	public GradientColorKey[] get_colorKeys() { }

	[CompilerGenerated]
	public static Gradient get_Empty() { }

	[CompilerGenerated]
	[IsReadOnly]
	public GradientMode get_mode() { }

	public Single[] GetAlpha() { }

	public Single[] GetAlphaTimes() { }

	public Vector4[] GetColors() { }

	public Single[] GetColorTimes() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Gradient gradient1, Gradient gradient2) { }

	public static Gradient op_Implicit(Gradient gradient) { }

	public static Gradient op_Implicit(Gradient gradient) { }

	public static bool op_Inequality(Gradient gradient1, Gradient gradient2) { }

	[CompilerGenerated]
	public void set_alphaKeys(GradientAlphaKey[] value) { }

	[CompilerGenerated]
	public void set_colorKeys(GradientColorKey[] value) { }

	[CompilerGenerated]
	public void set_mode(GradientMode value) { }

}

