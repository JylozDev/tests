namespace Models.References.Trigger;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public abstract class TriggerEventDescription : IEquatable<TriggerEventDescription>
{
	[Nullable(0)]
	internal class KinematicObjectsControllerStateChanged : TriggerEventDescription, IEquatable<KinematicObjectsControllerStateChanged>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerIndex>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int KinematicObjectsControllerIndex
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public KinematicObjectsControllerStateChanged(int KinematicObjectsControllerIndex) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerStateChanged(KinematicObjectsControllerStateChanged original) { }

		[CompilerGenerated]
		public virtual TriggerEventDescription <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerIndex) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerEventDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerStateChanged other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerIndex() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(KinematicObjectsControllerStateChanged left, KinematicObjectsControllerStateChanged right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(KinematicObjectsControllerStateChanged left, KinematicObjectsControllerStateChanged right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_KinematicObjectsControllerIndex(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class KinematicObjectsControllerTouchedByWheel : TriggerEventDescription, IEquatable<KinematicObjectsControllerTouchedByWheel>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerIndex>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int KinematicObjectsControllerIndex
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public KinematicObjectsControllerTouchedByWheel(int KinematicObjectsControllerIndex) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerTouchedByWheel(KinematicObjectsControllerTouchedByWheel original) { }

		[CompilerGenerated]
		public virtual TriggerEventDescription <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerIndex) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerEventDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerTouchedByWheel other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerIndex() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(KinematicObjectsControllerTouchedByWheel left, KinematicObjectsControllerTouchedByWheel right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(KinematicObjectsControllerTouchedByWheel left, KinematicObjectsControllerTouchedByWheel right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_KinematicObjectsControllerIndex(int value) { }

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
	protected TriggerEventDescription(TriggerEventDescription original) { }

	protected TriggerEventDescription() { }

	[CompilerGenerated]
	public abstract TriggerEventDescription <Clone>$() { }

	[NullableContext(0)]
	public TriggerEvent Build(ITriggerContext context) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TriggerEventDescription other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TriggerEventDescription left, TriggerEventDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TriggerEventDescription left, TriggerEventDescription right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

