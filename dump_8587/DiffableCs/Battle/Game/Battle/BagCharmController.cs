namespace Game.Battle;

public class BagCharmController : MonoBehaviour
{
	private const float _maxDirectionY = -0,01; //Field offset: 0x0
	public Transform charmPlaceholder; //Field offset: 0x20
	[Space]
	public Transform rootBone; //Field offset: 0x28
	public Transform firstBone; //Field offset: 0x30
	public Transform firstBoneBind; //Field offset: 0x38
	public Transform secondBone; //Field offset: 0x40
	[SerializeField]
	[Space]
	private float _inertiaStrength; //Field offset: 0x48
	[Range(0, 1)]
	public float latency; //Field offset: 0x4C
	private Vector3 _oldFirstBoneDirection; //Field offset: 0x50
	private Vector3 _oldSecondBoneDirection; //Field offset: 0x5C
	private Vector3 _firstBoneOffset; //Field offset: 0x68
	private Vector3 _secondBoneOffset; //Field offset: 0x74
	private float _firstBoneRadius; //Field offset: 0x80
	private float _secondBoneRadius; //Field offset: 0x84

	public BagCharmController() { }

	private void LateUpdate() { }

	private void Start() { }

}

