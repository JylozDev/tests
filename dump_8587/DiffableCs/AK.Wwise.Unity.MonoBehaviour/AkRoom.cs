//Type is in global namespace

[AddComponentMenu("Wwise/Spatial Audio/AkRoom")]
[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public class AkRoom : AkTriggerHandler
{
	internal struct OutdoorsRoomParameters
	{
		public AuxBus reverbAuxBus; //Field offset: 0x0
		public float reverbLevel; //Field offset: 0x8
		public float transmissionLoss; //Field offset: 0xC
		public float auxSendLevel; //Field offset: 0x10
		public bool keepRegistered; //Field offset: 0x14

		public static OutdoorsRoomParameters Default
		{
			 get { } //Length: 62
		}

		public OutdoorsRoomParameters(AuxBus in_reverbAuxBus, float in_reverbLevel, float in_transmissionLoss, float in_auxSendLevel, bool in_keepRegistered) { }

		public static OutdoorsRoomParameters get_Default() { }

	}

	[DefaultMember("Item")]
	internal class PriorityList
	{
		private class CompareByPriority : IComparer<AkRoom>
		{

			public CompareByPriority() { }

			public override int Compare(AkRoom a, AkRoom b) { }

		}

		private static readonly CompareByPriority s_compareByPriority; //Field offset: 0x0
		private List<AkRoom> rooms; //Field offset: 0x10

		public int Count
		{
			 get { } //Length: 60
		}

		public AkRoom Item
		{
			 get { } //Length: 81
		}

		private static PriorityList() { }

		public PriorityList() { }

		public void Add(AkRoom room) { }

		public int BinarySearch(AkRoom room) { }

		public void Clear() { }

		public bool Contains(AkRoom room) { }

		public int get_Count() { }

		public AkRoom get_Item(int index) { }

		public AkRoom GetHighestPriorityActiveAndEnabledRoom() { }

		public ulong GetHighestPriorityActiveAndEnabledRoomID() { }

		public void Remove(AkRoom room) { }

	}

	public static ulong INVALID_ROOM_ID; //Field offset: 0x0
	[CompilerGenerated]
	private static int <RoomCount>k__BackingField; //Field offset: 0x8
	private static ulong INVALID_ROOM_GAMEOBJECT_ID; //Field offset: 0x10
	private static OutdoorsRoomParameters _currentOutdoorsRoomParameters; //Field offset: 0x18
	[Tooltip("Higher number has a higher priority")]
	public int priority; //Field offset: 0x38
	public AuxBus reverbAuxBus; //Field offset: 0x40
	[Range(0, 1)]
	public float reverbLevel; //Field offset: 0x48
	[Range(0, 1)]
	public float transmissionLoss; //Field offset: 0x4C
	public AkRoomDistanceBehaviorLabel distanceBehavior; //Field offset: 0x50
	public Event roomToneEvent; //Field offset: 0x58
	[Range(0, 1)]
	[Tooltip("Send level for sounds that are posted on the room game object; adds reverb to ambience and room tones. Valid range: (0.f-1.f). A value of 0 disables the aux send.")]
	public float roomToneAuxSend; //Field offset: 0x60
	[Tooltip("Set to true to set this room as static: a room that will not move nor will its properties change during gameplay. A non-static room will check the state of its transform and the state of its properties each frame and update the room in Wwise if there is a change.")]
	public bool isStatic; //Field offset: 0x64
	private List<AkRoomAwareObject> roomAwareObjectsEntered; //Field offset: 0x68
	private List<AkRoomAwareObject> roomAwareObjectsDetectedWhileDisabled; //Field offset: 0x70
	public Collider roomCollider; //Field offset: 0x78
	private readonly Int32[] _roomStateHashCodes; //Field offset: 0x80
	private readonly Int32[] _transformStateHashCodes; //Field offset: 0x88
	private readonly Int32[] _geometryStateHashCodes; //Field offset: 0x90
	private int previousRoomState; //Field offset: 0x98
	private int previousTransformState; //Field offset: 0x9C
	private int previousGeometryTransformState; //Field offset: 0xA0
	private Mesh registeredMesh; //Field offset: 0xA8
	private Collider registeredCollider; //Field offset: 0xB0
	private AkSurfaceReflector surfaceReflector; //Field offset: 0xB8
	private AkRoomParams roomParams; //Field offset: 0xC0
	private AkTransform geometryInstanceTransform; //Field offset: 0xC8
	private bool roomParamsFilled; //Field offset: 0xD0
	private string roomName; //Field offset: 0xD8
	private bool bSentToWwise; //Field offset: 0xE0
	private bool bypassPortalSubtraction; //Field offset: 0xE1
	private bool isSolid; //Field offset: 0xE2
	private ulong geometryID; //Field offset: 0xE8
	private bool bGeometrySetByRoom; //Field offset: 0xF0
	private bool _isAReverbZoneInWwise; //Field offset: 0xF1
	private ulong _parentRoomID; //Field offset: 0xF8

	public static OutdoorsRoomParameters currentOutdoorsRoomParameters
	{
		 get { } //Length: 101
	}

	public bool IsAReverbZoneInWwise
	{
		 get { } //Length: 8
	}

	public ulong ParentRoomID
	{
		 get { } //Length: 8
	}

	public private static int RoomCount
	{
		[CompilerGenerated]
		 get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 83
	}

	[Obsolete("This functionality is deprecated as of Wwise v2021.1.0 and will be removed in a future release.")]
	public float wallOcclusion
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static AkRoom() { }

	public AkRoom() { }

	protected virtual void Awake() { }

	public void Exit(AkRoomAwareObject roomAwareObject) { }

	public static OutdoorsRoomParameters get_currentOutdoorsRoomParameters() { }

	public bool get_IsAReverbZoneInWwise() { }

	public ulong get_ParentRoomID() { }

	[CompilerGenerated]
	public static int get_RoomCount() { }

	public float get_wallOcclusion() { }

	public static ulong GetAkRoomID(AkRoom room) { }

	private Mesh GetColliderMesh() { }

	private Vector3 GetCubeScaleFromCapsule(Vector3 capsuleScale, float capsuleRadius, float capsuleHeight, int capsuleDirection) { }

	[Obsolete("This functionality is deprecated as of Wwise v2023.1.0 and will be removed in a future release.")]
	public ulong GetGeometryID() { }

	private int GetGeometryTransformState() { }

	public ulong GetID() { }

	private int GetRoomState() { }

	private int GetTransformState() { }

	public virtual void HandleEvent(GameObject in_gameObject) { }

	public bool IsAssociatedGeometryFromCollider() { }

	private bool IsRegisteredGeometryUpToDate() { }

	protected virtual void OnDestroy() { }

	private void OnDisable() { }

	public virtual void OnEnable() { }

	private void OnTriggerEnter(Collider in_other) { }

	private void OnTriggerExit(Collider in_other) { }

	public static uint PostEventOutdoors(Event in_event) { }

	public void PostRoomTone() { }

	public void RemoveReverbZone() { }

	[CompilerGenerated]
	private static void set_RoomCount(int value) { }

	public void set_wallOcclusion(float value) { }

	private void SetGeometryFromCollider() { }

	[Obsolete("This functionality is deprecated as of Wwise v2023.1.0 and will be removed in a future release.")]
	public void SetGeometryID(ulong id) { }

	private void SetGeometryInstanceFromCollider() { }

	public static void SetOutdoorsRoomParameters(OutdoorsRoomParameters in_outdoorsRoomParameters) { }

	public void SetReverbZone(AkRoom parentRoom, float transitionRegionWidth) { }

	public void SetRoom(ulong id) { }

	public void SetRoom() { }

	public static void StopOutdoors() { }

	private void StoreRegisteredGeometrySource() { }

	public bool TryEnter(AkRoomAwareObject roomAwareObject) { }

	private void Update() { }

	public bool UsesGeometry(ulong id) { }

}

