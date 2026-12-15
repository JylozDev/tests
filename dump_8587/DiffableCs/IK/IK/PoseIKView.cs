namespace IK;

public class PoseIKView : ManualBehaviour, IWeightedImpact
{
	[SerializeField]
	private DistancesIKView _distances; //Field offset: 0x20
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <Weight>k__BackingField; //Field offset: 0x28
	[SerializeField]
	public Transform[] _bones; //Field offset: 0x30
	[SerializeField]
	public Transform _target; //Field offset: 0x38
	[SerializeField]
	public Transform _root; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private string <Name>k__BackingField; //Field offset: 0x48
	private readonly Dictionary<String, Transform> _boneSet; //Field offset: 0x50
	private BlendArgs _blendArgs; //Field offset: 0x58
	private PoseIK _currentPose; //Field offset: 0x60
	private PoseIK _overridePose; //Field offset: 0x68
	private float _overrideWeight; //Field offset: 0x70
	private bool _hasDistance; //Field offset: 0x74

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override float Weight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public PoseIKView() { }

	private void ApplyPose(PoseIK poseIK, float weight, VisibleDistance distance) { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public override float get_Weight() { }

	private T GetBlendData(PoseBone<T> pose) { }

	public virtual void ManualUpdate() { }

	private void OnValidate() { }

	private void ResolveLocalPosition(Vector3 pose, Transform bone, float weight) { }

	private void ResolveLocalRotation(Quaternion pose, Transform bone, float weight) { }

	private void ResolveLookAtRotation(LookAtRotationData data, Transform bone, float weight) { }

	private void ResolveOffsetRotation(OffsetRotationData pose, Transform bone, float weight) { }

	private void ResolveRotation(RotationPoseData pose, Transform bone, float weight) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	public override void set_Weight(float value) { }

	public void SetBlendArgSource(BlendArgs args) { }

	public void SetOverridePose(PoseIK poseIK) { }

	public void SetOverrideWeight(float weight) { }

	public void SetPose(PoseIK poseIK) { }

	private void UpdateIK() { }

	private static bool ValidateDistance(VisibleDistance distance, PoseBone bone) { }

}

