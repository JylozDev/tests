namespace Models.Models.Triggers;

[Nullable(0)]
[NullableContext(1)]
public abstract class TriggerAction : IEquatable<TriggerAction>
{
	[NullableContext(0)]
	internal class Sequence : TriggerAction, IEquatable<Sequence>
	{
		[CompilerGenerated]
		private readonly TriggerAction[] <Actions>k__BackingField; //Field offset: 0x10

		public TriggerAction[] Actions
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

		public Sequence(TriggerAction[] Actions) { }

		[CompilerGenerated]
		protected Sequence(Sequence original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerAction <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out TriggerAction[] Actions) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerAction other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Sequence other) { }

		[CompilerGenerated]
		public TriggerAction[] get_Actions() { }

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
		public void set_Actions(TriggerAction[] value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class SetKinematicObjectsControllerChangeStateTimer : TriggerAction, IEquatable<SetKinematicObjectsControllerChangeStateTimer>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerEntityId>k__BackingField; //Field offset: 0x10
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

		public int KinematicObjectsControllerEntityId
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

		public SetKinematicObjectsControllerChangeStateTimer(int KinematicObjectsControllerEntityId, int Timer, bool IgnoreCooldown) { }

		[CompilerGenerated]
		protected SetKinematicObjectsControllerChangeStateTimer(SetKinematicObjectsControllerChangeStateTimer original) { }

		[CompilerGenerated]
		public virtual TriggerAction <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId, out int Timer, out bool IgnoreCooldown) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerAction other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SetKinematicObjectsControllerChangeStateTimer other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_IgnoreCooldown() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerEntityId() { }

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
		public void set_KinematicObjectsControllerEntityId(int value) { }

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
	protected TriggerAction(TriggerAction original) { }

	protected TriggerAction() { }

	[CompilerGenerated]
	public abstract TriggerAction <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TriggerAction other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TriggerAction left, TriggerAction right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TriggerAction left, TriggerAction right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

