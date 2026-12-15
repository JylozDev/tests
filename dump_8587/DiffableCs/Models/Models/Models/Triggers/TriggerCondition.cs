namespace Models.Models.Triggers;

[Nullable(0)]
[NullableContext(1)]
public abstract class TriggerCondition : IEquatable<TriggerCondition>
{
	[NullableContext(0)]
	internal class AndCondition : TriggerCondition, IEquatable<AndCondition>
	{
		[CompilerGenerated]
		private readonly TriggerCondition[] <Conditions>k__BackingField; //Field offset: 0x10

		public TriggerCondition[] Conditions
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

		public AndCondition(TriggerCondition[] Conditions) { }

		[CompilerGenerated]
		protected AndCondition(AndCondition original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerCondition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out TriggerCondition[] Conditions) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerCondition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AndCondition other) { }

		[CompilerGenerated]
		public TriggerCondition[] get_Conditions() { }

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
		public void set_Conditions(TriggerCondition[] value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class EventSourceEntityIsVehicleWithType : TriggerCondition, IEquatable<EventSourceEntityIsVehicleWithType>
	{
		[CompilerGenerated]
		private readonly VehicleTypeDescription <Type>k__BackingField; //Field offset: 0x10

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
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public EventSourceEntityIsVehicleWithType(VehicleTypeDescription Type) { }

		[CompilerGenerated]
		protected EventSourceEntityIsVehicleWithType(EventSourceEntityIsVehicleWithType original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerCondition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out VehicleTypeDescription Type) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerCondition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(EventSourceEntityIsVehicleWithType other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public VehicleTypeDescription get_Type() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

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
		public void set_Type(VehicleTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class KinematicObjectsControllerInTransitionToState : TriggerCondition, IEquatable<KinematicObjectsControllerInTransitionToState>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerEntityId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly KinematicObjectMovementStateDescription <State>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public int KinematicObjectsControllerEntityId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public KinematicObjectMovementStateDescription State
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public KinematicObjectsControllerInTransitionToState(int KinematicObjectsControllerEntityId, KinematicObjectMovementStateDescription State) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerInTransitionToState(KinematicObjectsControllerInTransitionToState original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerCondition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId, out KinematicObjectMovementStateDescription State) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerCondition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerInTransitionToState other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerEntityId() { }

		[CompilerGenerated]
		public KinematicObjectMovementStateDescription get_State() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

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
		public void set_KinematicObjectsControllerEntityId(int value) { }

		[CompilerGenerated]
		public void set_State(KinematicObjectMovementStateDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class KinematicObjectsControllerState : TriggerCondition, IEquatable<KinematicObjectsControllerState>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerEntityId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly KinematicObjectMovementStateDescription <State>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public int KinematicObjectsControllerEntityId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public KinematicObjectMovementStateDescription State
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public KinematicObjectsControllerState(int KinematicObjectsControllerEntityId, KinematicObjectMovementStateDescription State) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerState(KinematicObjectsControllerState original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TriggerCondition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId, out KinematicObjectMovementStateDescription State) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerCondition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerState other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerEntityId() { }

		[CompilerGenerated]
		public KinematicObjectMovementStateDescription get_State() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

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
		public void set_KinematicObjectsControllerEntityId(int value) { }

		[CompilerGenerated]
		public void set_State(KinematicObjectMovementStateDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class KinematicObjectsControllerTransitionState : TriggerCondition, IEquatable<KinematicObjectsControllerTransitionState>
	{
		[CompilerGenerated]
		private readonly int <KinematicObjectsControllerEntityId>k__BackingField; //Field offset: 0x10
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

		public int KinematicObjectsControllerEntityId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public KinematicObjectsControllerTransitionState(int KinematicObjectsControllerEntityId, bool InTransition) { }

		[CompilerGenerated]
		protected KinematicObjectsControllerTransitionState(KinematicObjectsControllerTransitionState original) { }

		[CompilerGenerated]
		public virtual TriggerCondition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId, out bool InTransition) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerCondition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KinematicObjectsControllerTransitionState other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_InTransition() { }

		[CompilerGenerated]
		public int get_KinematicObjectsControllerEntityId() { }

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
		public void set_KinematicObjectsControllerEntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class NoCondition : TriggerCondition, IEquatable<NoCondition>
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
		public virtual TriggerCondition <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TriggerCondition other) { }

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
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected TriggerCondition(TriggerCondition original) { }

	protected TriggerCondition() { }

	[CompilerGenerated]
	public abstract TriggerCondition <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TriggerCondition other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TriggerCondition left, TriggerCondition right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TriggerCondition left, TriggerCondition right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

