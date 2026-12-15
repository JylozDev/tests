namespace Models.References.Trigger;

public class LocationTriggerDescription : IEquatable<LocationTriggerDescription>
{
	[CompilerGenerated]
	private readonly TriggerEvent <Event>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TriggerCondition <Condition>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TriggerAction <Action>k__BackingField; //Field offset: 0x20

	public TriggerAction Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TriggerCondition Condition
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

	public TriggerEvent Event
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationTriggerDescription(TriggerEvent Event, TriggerCondition Condition, TriggerAction Action) { }

	[CompilerGenerated]
	protected LocationTriggerDescription(LocationTriggerDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationTriggerDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out TriggerEvent Event, out TriggerCondition Condition, out TriggerAction Action) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationTriggerDescription other) { }

	[CompilerGenerated]
	public TriggerAction get_Action() { }

	[CompilerGenerated]
	public TriggerCondition get_Condition() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public TriggerEvent get_Event() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationTriggerDescription left, LocationTriggerDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationTriggerDescription left, LocationTriggerDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Action(TriggerAction value) { }

	[CompilerGenerated]
	public void set_Condition(TriggerCondition value) { }

	[CompilerGenerated]
	public void set_Event(TriggerEvent value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

