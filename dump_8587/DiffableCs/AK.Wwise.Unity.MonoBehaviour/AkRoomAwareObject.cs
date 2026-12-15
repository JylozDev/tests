//Type is in global namespace

[AddComponentMenu("Wwise/Spatial Audio/AkRoomAwareObject")]
[DisallowMultipleComponent]
[RequireComponent(typeof(AkGameObj))]
public class AkRoomAwareObject : MonoBehaviour
{
	private static readonly Dictionary<Collider, AkRoomAwareObject> ColliderToRoomAwareObjectMap; //Field offset: 0x0
	public Collider m_Collider; //Field offset: 0x20
	public readonly PriorityList roomPriorityList; //Field offset: 0x28
	private int _roomCollisionsId; //Field offset: 0x30

	private static AkRoomAwareObject() { }

	public AkRoomAwareObject() { }

	private void Awake() { }

	public void EnteredRoom(AkRoom room) { }

	public void ExitedRoom(AkRoom room) { }

	public static AkRoomAwareObject GetAkRoomAwareObjectFromCollider(Collider collider) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetGameObjectInHighestPriorityActiveAndEnabledRoom() { }

	private void SetGameObjectInRoom(AkRoom room) { }

}

