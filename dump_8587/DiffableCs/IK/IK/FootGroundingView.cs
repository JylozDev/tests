namespace IK;

[ExecuteAlways]
public class FootGroundingView : MonoBehaviour
{
	[SerializeField]
	private LimbIKView _leftLeg; //Field offset: 0x20
	[SerializeField]
	private LimbIKView _rightLeg; //Field offset: 0x28
	[SerializeField]
	private Transform _leftFoot; //Field offset: 0x30
	[SerializeField]
	private Transform _rightFoot; //Field offset: 0x38
	[SerializeField]
	private Transform _pelvis; //Field offset: 0x40
	[SerializeField]
	private string _groundNamePrefix; //Field offset: 0x48
	[SerializeField]
	private string _groundNameSuffix; //Field offset: 0x50
	[SerializeField]
	private float _rayUp; //Field offset: 0x58
	[SerializeField]
	private float _rayDown; //Field offset: 0x5C
	[SerializeField]
	private float _maxSlope; //Field offset: 0x60
	[Range(0, 1)]
	[SerializeField]
	private float _weight; //Field offset: 0x64
	[SerializeField]
	[Tooltip("Применять IK в превью таймлайна. Выключается после запекания, иначе коррекция наложится дважды.")]
	private bool _livePreview; //Field offset: 0x68

	public LimbIKView LeftLeg
	{
		 get { } //Length: 5
	}

	public bool LivePreview
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public Transform Pelvis
	{
		 get { } //Length: 5
	}

	public LimbIKView RightLeg
	{
		 get { } //Length: 5
	}

	public FootGroundingView() { }

	public LimbIKView get_LeftLeg() { }

	public bool get_LivePreview() { }

	public Transform get_Pelvis() { }

	public LimbIKView get_RightLeg() { }

	public void set_LivePreview(bool value) { }

}

