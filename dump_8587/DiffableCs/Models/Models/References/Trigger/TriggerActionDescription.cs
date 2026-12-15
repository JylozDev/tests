namespace Models.References.Trigger;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public abstract class TriggerActionDescription : IEquatable<TriggerActionDescription>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public ITriggerContext context; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal TriggerAction <Build>b__0(TriggerActionDescription actionDescription) { }

	}

	[NullableContext(0)]
	internal class Sequence : TriggerActionDescription, IEquatable<Sequence>
	{
		[CompilerGenerated]
		private readonly TriggerActionDescription[] <Actions>k__BackingField; //Field offset: 0x10

		public TriggerActionDescription[] Actions
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public Sequence(TriggerActionDescription[] Actions) { }

		[CompilerGenerated]
		protected Sequence(Sequence original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerActionDescription <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out TriggerActionDescription[] Actions) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerActionDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Sequence other) { }

		[CompilerGenerated]
		public TriggerActionDescription[] get_Actions() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Sequence left, Sequence right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Sequence left, Sequence right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Actions(TriggerActionDescription[] value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class SetKinematicObjectsControllerChangeStateTimer : TriggerActionDescription, IEquatable<SetKinematicObjectsControllerChangeStateTimer>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerIndex>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <Timer>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly bool <IgnoreCooldown>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public bool IgnoreCooldown
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int KinematicObjectsControllerIndex
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int Timer
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public SetKinematicObjectsControllerChangeStateTimer(int KinematicObjectsControllerIndex, int Timer, bool IgnoreCooldown) { }

		[CompilerGenerated]
		protected SetKinematicObjectsControllerChangeStateTimer(SetKinematicObjectsControllerChangeStateTimer original) { }

		[CompilerGenerated]
		public virtual TriggerActionDescription <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerIndex, out int Timer, out bool IgnoreCooldown) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerActionDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SetKinematicObjectsControllerChangeStateTimer other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_IgnoreCooldown() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerIndex() { }

		[CompilerGenerated]
		public int get_Timer() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SetKinematicObjectsControllerChangeStateTimer left, SetKinematicObjectsControllerChangeStateTimer right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SetKinematicObjectsControllerChangeStateTimer left, SetKinematicObjectsControllerChangeStateTimer right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_IgnoreCooldown(bool value) { }

		[CompilerGenerated]
		public void set_KinematicObjectsControllerIndex(int value) { }

		[CompilerGenerated]
		public void set_Timer(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected TriggerActionDescription(TriggerActionDescription original) { }

	protected TriggerActionDescription() { }

	[CompilerGenerated]
	public abstract TriggerActionDescription <Clone>$() { }

	[NullableContext(0)]
	public TriggerAction Build(ITriggerContext context) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TriggerActionDescription other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TriggerActionDescription left, TriggerActionDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TriggerActionDescription left, TriggerActionDescription right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

