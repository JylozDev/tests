namespace Models.References.Door;

public class LocationBuilderDoorDescription : IEquatable<LocationBuilderDoorDescription>
{
	[CompilerGenerated]
	private readonly LocationDoorBaseDescription <BaseDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x18

	public LocationDoorBaseDescription BaseDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationBuilderDoorDescription(LocationDoorBaseDescription BaseDescription, InteractDescription InteractDescription) { }

	[CompilerGenerated]
	protected LocationBuilderDoorDescription(LocationBuilderDoorDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationBuilderDoorDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out LocationDoorBaseDescription BaseDescription, out InteractDescription InteractDescription) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationBuilderDoorDescription other) { }

	[CompilerGenerated]
	public LocationDoorBaseDescription get_BaseDescription() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationBuilderDoorDescription left, LocationBuilderDoorDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationBuilderDoorDescription left, LocationBuilderDoorDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_BaseDescription(LocationDoorBaseDescription value) { }

	[CompilerGenerated]
	public void set_InteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

