namespace Game.Battle.EntityModel.Player.Debug;

[Nullable(0)]
[NullableContext(1)]
public class ColorScheme : IEquatable<ColorScheme>
{
	[CompilerGenerated]
	private readonly Color <Trace>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Color <HitMarker>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Color <HitBoxShapes>k__BackingField; //Field offset: 0x30

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public Color HitBoxShapes
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Color HitMarker
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Color Trace
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ColorScheme(Color Trace, Color HitMarker, Color HitBoxShapes) { }

	[CompilerGenerated]
	protected ColorScheme(ColorScheme original) { }

	[CompilerGenerated]
	public override ColorScheme <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Color Trace, out Color HitMarker, out Color HitBoxShapes) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ColorScheme other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public Color get_HitBoxShapes() { }

	[CompilerGenerated]
	public Color get_HitMarker() { }

	[CompilerGenerated]
	public Color get_Trace() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ColorScheme left, ColorScheme right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ColorScheme left, ColorScheme right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_HitBoxShapes(Color value) { }

	[CompilerGenerated]
	public void set_HitMarker(Color value) { }

	[CompilerGenerated]
	public void set_Trace(Color value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

