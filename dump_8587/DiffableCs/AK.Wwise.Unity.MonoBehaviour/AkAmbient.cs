//Type is in global namespace

[AddComponentMenu("Wwise/AkAmbient")]
public class AkAmbient : AkEvent
{
	public static Dictionary<UInt32, AkMultiPosEvent> multiPosEventTree; //Field offset: 0x0
	private static Color SPHERE_DEFAULT_COLOR; //Field offset: 0x8
	public AkMultiPositionType MultiPositionType; //Field offset: 0x98
	public MultiPositionTypeLabel multiPositionTypeLabel; //Field offset: 0x9C
	public Color attenuationSphereColor; //Field offset: 0xA0
	public AkAmbientLargeModePositioner[] LargeModePositions; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	public List<Vector3> multiPositionArray; //Field offset: 0xB8

	private static AkAmbient() { }

	public AkAmbient() { }

	private AkPositionArray BuildAkPositionArray() { }

	public AkPositionArray BuildMultiDirectionArray(AkMultiPosEvent eventPosList) { }

	public virtual void HandleEvent(GameObject in_gameObject) { }

	protected void OnDestroy() { }

	private void OnDisable() { }

	public void OnDrawGizmosSelected() { }

	public virtual void OnEnable() { }

	protected virtual void Start() { }

}

