//Type is in global namespace

[AddComponentMenu("Wwise/Spatial Audio/AkRoomPortal")]
[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider))]
public class AkRoomPortal : AkTriggerHandler
{
	[IsReadOnly]
	private struct PortalValidationCheck
	{
		public readonly bool Passed; //Field offset: 0x0
		public readonly string ErrorMessage; //Field offset: 0x8
		public readonly object Context; //Field offset: 0x10

		private PortalValidationCheck(bool passed, string errorMessage, object context) { }

		public static PortalValidationCheck Fail(string errorMessage, object context) { }

		public static PortalValidationCheck Pass() { }

	}

	internal enum State : int
	{
		Closed = 0,
		Open = 1,
	}

	private static readonly Color _portalColor; //Field offset: 0x0
	public const int MAX_ROOMS_PER_PORTAL = 2; //Field offset: 0x0
	private static readonly Color _portalCenterLineColor; //Field offset: 0x10
	private static readonly Collider[] _overlapResults; //Field offset: 0x20
	public State initialState; //Field offset: 0x38
	private bool active; //Field offset: 0x3C
	public List<Int32> closePortalTriggerList; //Field offset: 0x40
	[SerializeField]
	private AkRoom[] rooms; //Field offset: 0x48
	[Tooltip("Set to true to set this portal as static: a portal that will not move during gameplay. A non-static portal will check the state of its transform each frame and update the portal in Wwise if there is a change.")]
	public bool isStatic; //Field offset: 0x50
	private PriorityList[] roomList; //Field offset: 0x58
	private AkTransform portalTransform; //Field offset: 0x60
	private AkExtent portalExtent; //Field offset: 0x68
	private string portalName; //Field offset: 0x70
	public BoxCollider portalCollider; //Field offset: 0x78
	private bool portalSet; //Field offset: 0x80
	private bool portalNeedsUpdate; //Field offset: 0x81
	private bool sidePositionsCached; //Field offset: 0x82
	private readonly Vector3[] sidePositions; //Field offset: 0x88
	private UInt64[] previousRoomIDs; //Field offset: 0x90

	public AkRoom backRoom
	{
		 get { } //Length: 39
	}

	private ulong backRoomID
	{
		private get { } //Length: 343
	}

	public AkRoom frontRoom
	{
		 get { } //Length: 39
	}

	private ulong frontRoomID
	{
		private get { } //Length: 343
	}

	public bool IsValid
	{
		 get { } //Length: 301
	}

	public bool portalActive
	{
		 get { } //Length: 5
		 set { } //Length: 17
	}

	private static AkRoomPortal() { }

	public AkRoomPortal() { }

	protected virtual void Awake() { }

	private Vector3 CalculateSidePosition(int index) { }

	private PortalValidationCheck CheckReverbZoneParentRelationship(AkRoom reverbZoneCandidateRoom, ulong otherRoomID, string reverbZoneCandidateLabel) { }

	private PortalValidationCheck CheckRoomsAreDifferent() { }

	public void Close() { }

	public void ClosePortal(GameObject in_gameObject) { }

	private void FillRoomList(Vector3 position, PriorityList list) { }

	public void FindOverlappingRooms() { }

	public AkRoom get_backRoom() { }

	private ulong get_backRoomID() { }

	public AkRoom get_frontRoom() { }

	private ulong get_frontRoomID() { }

	public bool get_IsValid() { }

	public bool get_portalActive() { }

	public ulong GetID() { }

	public AkRoom GetRoom(int index) { }

	private Vector3 GetSidePosition(int index) { }

	public virtual void HandleEvent(GameObject in_gameObject) { }

	private bool IsRoomActive(AkRoom in_room) { }

	public bool isSetInWwise() { }

	protected virtual void OnDestroy() { }

	private void OnDisable() { }

	public virtual void OnEnable() { }

	public void Open() { }

	public bool Overlaps(AkRoom room) { }

	private bool ReportIfInvalid(PortalValidationCheck check) { }

	public void ResetRooms() { }

	public void set_portalActive(bool value) { }

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void SetBackRoom(AkRoom room) { }

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void SetFrontRoom(AkRoom room) { }

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void SetRoom(int in_roomIndex, AkRoom in_room) { }

	private void SetRoomPortal() { }

	protected virtual void Start() { }

	private void Update() { }

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void UpdateOverlappingRooms() { }

	public void UpdateRoomPortal() { }

	public bool UpdateRooms() { }

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void UpdateSoundEngineRoomIDs() { }

	public bool ValidateWithError() { }

}

