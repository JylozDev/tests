namespace Models.Models.KinematicObjectsController;

public class KinematicObjectsControllerModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly KinematicObjectsControllerDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<KinematicObjectModel> <KinematicObjects>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreBodies>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PhysicsBodyId, KinematicObjectModel> <BodyIdToKinematicObject>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<Int32, DamageZoneModel> <KinematicObjectIndexToDamageZone>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly KinematicObjectsControllerInitializeModel <Initialize>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly KinematicObjectsControllerDestroyModel <Destroy>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly KinematicObjectsControllerStateChangeRequestModel <StateChangeRequest>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IKinematicObjectsControllerStateChangeCooldownModel <StateChangeCooldown>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly RequestModel<Unit> <StateChangeByObstacleRequest>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IKinematicObjectsControllerStateModel <State>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ITimelineDataModel<KinematicObjectsControllerTimelineData> <TimelineData>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TimelineSnapshotsData<KinematicObjectsControllerTimelineData> <Snapshots>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TimelineExtrapolationsData<KinematicObjectsControllerTimelineData> <Extrapolation>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private IInteractEntityModel <VehicleInteractEntityModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private IInteractEntityModel <CharacterInteractEntityModel>k__BackingField; //Field offset: 0x90

	public IReadOnlyDictionary<PhysicsBodyId, KinematicObjectModel> BodyIdToKinematicObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public internal IInteractEntityModel CharacterInteractEntityModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public KinematicObjectsControllerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimelineExtrapolationsData<KinematicObjectsControllerTimelineData> Extrapolation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public KinematicObjectsControllerInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, DamageZoneModel> KinematicObjectIndexToDamageZone
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<KinematicObjectModel> KinematicObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPositionModel Position
	{
		 get { } //Length: 175
	}

	public TimelineSnapshotsData<KinematicObjectsControllerTimelineData> Snapshots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IKinematicObjectsControllerStateModel State
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RequestModel<Unit> StateChangeByObstacleRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IKinematicObjectsControllerStateChangeCooldownModel StateChangeCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerStateChangeRequestModel StateChangeRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITimelineDataModel<KinematicObjectsControllerTimelineData> TimelineData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public internal IInteractEntityModel VehicleInteractEntityModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public KinematicObjectsControllerModel(int id, int index, KinematicObjectsControllerDescription description, KinematicObjectsControllerData data, bool buildTimelineModels, HashSet<PhysicsBodyId> interactIgnoreBodies) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PhysicsBodyId, KinematicObjectModel> get_BodyIdToKinematicObject() { }

	[CompilerGenerated]
	public IInteractEntityModel get_CharacterInteractEntityModel() { }

	[CompilerGenerated]
	public KinematicObjectsControllerDescription get_Description() { }

	[CompilerGenerated]
	public KinematicObjectsControllerDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public TimelineExtrapolationsData<KinematicObjectsControllerTimelineData> get_Extrapolation() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public KinematicObjectsControllerInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreBodies() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<Int32, DamageZoneModel> get_KinematicObjectIndexToDamageZone() { }

	[CompilerGenerated]
	public IReadOnlyList<KinematicObjectModel> get_KinematicObjects() { }

	public IPositionModel get_Position() { }

	[CompilerGenerated]
	public TimelineSnapshotsData<KinematicObjectsControllerTimelineData> get_Snapshots() { }

	[CompilerGenerated]
	public IKinematicObjectsControllerStateModel get_State() { }

	[CompilerGenerated]
	public RequestModel<Unit> get_StateChangeByObstacleRequest() { }

	[CompilerGenerated]
	public IKinematicObjectsControllerStateChangeCooldownModel get_StateChangeCooldown() { }

	[CompilerGenerated]
	public KinematicObjectsControllerStateChangeRequestModel get_StateChangeRequest() { }

	[CompilerGenerated]
	public ITimelineDataModel<KinematicObjectsControllerTimelineData> get_TimelineData() { }

	[CompilerGenerated]
	public IInteractEntityModel get_VehicleInteractEntityModel() { }

	[CompilerGenerated]
	internal void set_CharacterInteractEntityModel(IInteractEntityModel value) { }

	[CompilerGenerated]
	internal void set_VehicleInteractEntityModel(IInteractEntityModel value) { }

}

