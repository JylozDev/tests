//Type is in global namespace

[AddComponentMenu("Wwise/AkEnvironmentPortal")]
[RequireComponent(typeof(BoxCollider))]
public class AkEnvironmentPortal : MonoBehaviour
{
	public const int MAX_ENVIRONMENTS_PER_PORTAL = 2; //Field offset: 0x0
	public Vector3 axis; //Field offset: 0x20
	public AkEnvironment[] environments; //Field offset: 0x30
	private BoxCollider m_BoxCollider; //Field offset: 0x38

	private BoxCollider BoxCollider
	{
		private get { } //Length: 138
	}

	public bool EnvironmentsShareAuxBus
	{
		 get { } //Length: 459
	}

	public AkEnvironmentPortal() { }

	private BoxCollider get_BoxCollider() { }

	public bool get_EnvironmentsShareAuxBus() { }

	public float GetAuxSendValueForPosition(Vector3 in_position, int index) { }

}

