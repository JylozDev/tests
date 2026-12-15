namespace Models.Models.Triggers;

[Nullable(0)]
[NullableContext(1)]
public abstract class TriggerEvent : IEquatable<TriggerEvent>
{
	[Nullable(0)]
	internal class KinematicObjectsControllerStateChanged : TriggerEvent, IEquatable<KinematicObjectsControllerStateChanged>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerEntityId>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int KinematicObjectsControllerEntityId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public KinematicObjectsControllerStateChanged(int KinematicObjectsControllerEntityId) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerStateChanged(KinematicObjectsControllerStateChanged original) { }

		[CompilerGenerated]
		public virtual TriggerEvent <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerEvent other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerStateChanged other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerEntityId() { }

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
		public void set_KinematicObjectsControllerEntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class KinematicObjectsControllerTouchedByWheel : TriggerEvent, IEquatable<KinematicObjectsControllerTouchedByWheel>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerEntityId>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int KinematicObjectsControllerEntityId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public KinematicObjectsControllerTouchedByWheel(int KinematicObjectsControllerEntityId) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerTouchedByWheel(KinematicObjectsControllerTouchedByWheel original) { }

		[CompilerGenerated]
		public virtual TriggerEvent <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerEvent other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerTouchedByWheel other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerEntityId() { }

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
		public void set_KinematicObjectsControllerEntityId(int value) { }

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
	protected TriggerEvent(TriggerEvent original) { }

	protected TriggerEvent() { }

	[CompilerGenerated]
	public abstract TriggerEvent <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TriggerEvent other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TriggerEvent left, TriggerEvent right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TriggerEvent left, TriggerEvent right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

