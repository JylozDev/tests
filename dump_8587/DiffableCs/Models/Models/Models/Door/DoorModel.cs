namespace Models.Models.Door;

public class DoorModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Width", "Height", "Length"})]
		public static Func<DoorBreakableColliderDescription, ValueTuple`3<Single, Single, Single>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ValueTuple<Single, Single, Single> <.ctor>b__0_0(DoorBreakableColliderDescription description) { }

	}

	[CompilerGenerated]
	private readonly DescriptionModel<LocationDoorBaseDescription> <DescriptionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DoorInitializeModel <Initialize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DoorDestroyModel <Destroy>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DoorPhysicsBodiesModel <Bodies>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DoorStateModel <State>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InteractPositionModel <Position>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly DoorPhysicsModel <DoorPhysicsModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly OpenCloseRequestModel <OpenCloseRequestModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IEventModel <StateChanged>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly DoorStateChangeCooldownModel <StateChangeCooldown>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ShotEventsModel <ShotEvents>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly BreakableColliderBreakEventsModel <BreakEvents>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly List<DoorBreakableColliderModel> <BreakableColliderModels>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly BreakableColliderHitsModel<DoorBreakableColliderDescription> <BreakableColliderHits>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly DoorBreakableColliderPositionsModel <BreakableColliderPositionsModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly EventsModel <Events>k__BackingField; //Field offset: 0x90

	public DoorPhysicsBodiesModel Bodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderHitsModel<DoorBreakableColliderDescription> BreakableColliderHits
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<DoorBreakableColliderModel> BreakableColliderModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorBreakableColliderPositionsModel BreakableColliderPositionsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BreakableColliderBreakEventsModel BreakEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DescriptionModel<LocationDoorBaseDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorPhysicsModel DoorPhysicsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EventsModel Events
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Id
	{
		 get { } //Length: 69
	}

	public DoorInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OpenCloseRequestModel OpenCloseRequestModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractPositionModel Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShotEventsModel ShotEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorStateModel State
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorStateChangeCooldownModel StateChangeCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEventModel StateChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorModel(IPrimitiveData<DoorStateDescription> state, IPrimitiveData<Int64> lastStateChangeTs, ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData`1<Boolean>> breakableCollidersBroken, DictionaryData<Int32, BreakableColliderHitData> breakableCollidersHits) { }

	[CompilerGenerated]
	public DoorPhysicsBodiesModel get_Bodies() { }

	[CompilerGenerated]
	public BreakableColliderHitsModel<DoorBreakableColliderDescription> get_BreakableColliderHits() { }

	[CompilerGenerated]
	public List<DoorBreakableColliderModel> get_BreakableColliderModels() { }

	[CompilerGenerated]
	public DoorBreakableColliderPositionsModel get_BreakableColliderPositionsModel() { }

	[CompilerGenerated]
	public BreakableColliderBreakEventsModel get_BreakEvents() { }

	[CompilerGenerated]
	public DescriptionModel<LocationDoorBaseDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public DoorDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public DoorPhysicsModel get_DoorPhysicsModel() { }

	[CompilerGenerated]
	public EventsModel get_Events() { }

	public int get_Id() { }

	[CompilerGenerated]
	public DoorInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public OpenCloseRequestModel get_OpenCloseRequestModel() { }

	[CompilerGenerated]
	public InteractPositionModel get_Position() { }

	[CompilerGenerated]
	public ShotEventsModel get_ShotEvents() { }

	[CompilerGenerated]
	public DoorStateModel get_State() { }

	[CompilerGenerated]
	public DoorStateChangeCooldownModel get_StateChangeCooldown() { }

	[CompilerGenerated]
	public IEventModel get_StateChanged() { }

}

