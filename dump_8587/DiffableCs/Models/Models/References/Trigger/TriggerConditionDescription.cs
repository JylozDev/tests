namespace Models.References.Trigger;

[BinarySerializable]
public abstract class TriggerConditionDescription : IEquatable<TriggerConditionDescription>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public ITriggerContext context; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal TriggerCondition <Build>b__0(TriggerConditionDescription condition) { }

	}

	internal class AndCondition : TriggerConditionDescription, IEquatable<AndCondition>
	{
		[CompilerGenerated]
		private readonly TriggerConditionDescription[] <Conditions>k__BackingField; //Field offset: 0x10

		public TriggerConditionDescription[] Conditions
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

		public AndCondition(TriggerConditionDescription[] Conditions) { }

		[CompilerGenerated]
		protected AndCondition(AndCondition original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerConditionDescription <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out TriggerConditionDescription[] Conditions) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerConditionDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AndCondition other) { }

		[CompilerGenerated]
		public TriggerConditionDescription[] get_Conditions() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AndCondition left, AndCondition right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AndCondition left, AndCondition right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Conditions(TriggerConditionDescription[] value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class EventSourceEntityIsVehicleWithType : TriggerConditionDescription, IEquatable<EventSourceEntityIsVehicleWithType>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public VehicleTypeDescription type; //Field offset: 0x10

			public <>c__DisplayClass8_0() { }

			internal VehicleTypeDescription <New>b__0() { }

		}

		[CompilerGenerated]
		private readonly Func<VehicleTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public VehicleTypeDescription Type
		{
			 get { } //Length: 37
		}

		public Func<VehicleTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public EventSourceEntityIsVehicleWithType(Func<VehicleTypeDescription> typeFunc) { }

		[CompilerGenerated]
		protected EventSourceEntityIsVehicleWithType(EventSourceEntityIsVehicleWithType original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerConditionDescription <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerConditionDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(EventSourceEntityIsVehicleWithType other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		public VehicleTypeDescription get_Type() { }

		[CompilerGenerated]
		public Func<VehicleTypeDescription> get_TypeFunc() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		public static EventSourceEntityIsVehicleWithType New(VehicleTypeDescription type) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(EventSourceEntityIsVehicleWithType left, EventSourceEntityIsVehicleWithType right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(EventSourceEntityIsVehicleWithType left, EventSourceEntityIsVehicleWithType right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class KinematicObjectsControllerInTransitionToState : TriggerConditionDescription, IEquatable<KinematicObjectsControllerInTransitionToState>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public KinematicObjectMovementStateDescription state; //Field offset: 0x10

			public <>c__DisplayClass11_0() { }

			internal KinematicObjectMovementStateDescription <New>b__0() { }

		}

		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerIndex>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly Func<KinematicObjectMovementStateDescription> <StateFunc>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public int KinematicObjectsControllerIndex
		{
			[CompilerGenerated]
			 get { } //Length: 95
		}

		public KinematicObjectMovementStateDescription State
		{
			 get { } //Length: 37
		}

		public Func<KinematicObjectMovementStateDescription> StateFunc
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public KinematicObjectsControllerInTransitionToState(int kinematicObjectsControllerIndex, Func<KinematicObjectMovementStateDescription> stateFunc) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerInTransitionToState(KinematicObjectsControllerInTransitionToState original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerConditionDescription <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerConditionDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerInTransitionToState other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerIndex() { }

		public KinematicObjectMovementStateDescription get_State() { }

		[CompilerGenerated]
		public Func<KinematicObjectMovementStateDescription> get_StateFunc() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		public static KinematicObjectsControllerInTransitionToState New(int kinematicObjectsControllerIndex, KinematicObjectMovementStateDescription state) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(KinematicObjectsControllerInTransitionToState left, KinematicObjectsControllerInTransitionToState right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(KinematicObjectsControllerInTransitionToState left, KinematicObjectsControllerInTransitionToState right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class KinematicObjectsControllerState : TriggerConditionDescription, IEquatable<KinematicObjectsControllerState>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public KinematicObjectMovementStateDescription state; //Field offset: 0x10

			public <>c__DisplayClass11_0() { }

			internal KinematicObjectMovementStateDescription <New>b__0() { }

		}

		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerIndex>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly Func<KinematicObjectMovementStateDescription> <StateFunc>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public int KinematicObjectsControllerIndex
		{
			[CompilerGenerated]
			 get { } //Length: 95
		}

		public KinematicObjectMovementStateDescription State
		{
			 get { } //Length: 37
		}

		public Func<KinematicObjectMovementStateDescription> StateFunc
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public KinematicObjectsControllerState(int kinematicObjectsControllerIndex, Func<KinematicObjectMovementStateDescription> stateFunc) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerState(KinematicObjectsControllerState original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerConditionDescription <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerConditionDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerState other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerIndex() { }

		public KinematicObjectMovementStateDescription get_State() { }

		[CompilerGenerated]
		public Func<KinematicObjectMovementStateDescription> get_StateFunc() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		public static KinematicObjectsControllerState New(int kinematicObjectsControllerIndex, KinematicObjectMovementStateDescription state) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(KinematicObjectsControllerState left, KinematicObjectsControllerState right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(KinematicObjectsControllerState left, KinematicObjectsControllerState right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class KinematicObjectsControllerTransitionState : TriggerConditionDescription, IEquatable<KinematicObjectsControllerTransitionState>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerIndex>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly bool <InTransition>k__BackingField; //Field offset: 0x14

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public bool InTransition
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

		public KinematicObjectsControllerTransitionState(int KinematicObjectsControllerIndex, bool InTransition) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerTransitionState(KinematicObjectsControllerTransitionState original) { }

		[CompilerGenerated]
		public virtual TriggerConditionDescription <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerIndex, out bool InTransition) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerConditionDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerTransitionState other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_InTransition() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerIndex() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(KinematicObjectsControllerTransitionState left, KinematicObjectsControllerTransitionState right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(KinematicObjectsControllerTransitionState left, KinematicObjectsControllerTransitionState right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_InTransition(bool value) { }

		[CompilerGenerated]
		public void set_KinematicObjectsControllerIndex(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class NoCondition : TriggerConditionDescription, IEquatable<NoCondition>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public NoCondition() { }

		[CompilerGenerated]
		protected NoCondition(NoCondition original) { }

		[CompilerGenerated]
		public virtual TriggerConditionDescription <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerConditionDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(NoCondition other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(NoCondition left, NoCondition right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(NoCondition left, NoCondition right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected TriggerConditionDescription(TriggerConditionDescription original) { }

	protected TriggerConditionDescription() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract TriggerConditionDescription <Clone>$() { }

	public TriggerCondition Build(ITriggerContext context) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TriggerConditionDescription other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TriggerConditionDescription left, TriggerConditionDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TriggerConditionDescription left, TriggerConditionDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

