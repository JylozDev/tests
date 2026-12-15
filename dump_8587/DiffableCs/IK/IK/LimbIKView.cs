namespace IK;

[ExecuteInEditMode]
public class LimbIKView : ManualBehaviour, IWeightedImpact
{
	[CompilerGenerated]
	[SerializeField]
	private Transform <Target>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <Hint>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private DistancesIKView _distancesIKView; //Field offset: 0x30
	[SerializeField]
	private LimbIKPrecision _precision; //Field offset: 0x38
	[SerializeField]
	private Transform[] _bones; //Field offset: 0x40
	[SerializeField]
	private int _hintIndex; //Field offset: 0x48
	[SerializeField]
	private int _iterations; //Field offset: 0x4C
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <Weight>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private string <Name>k__BackingField; //Field offset: 0x58
	private Vector3[] _positionsBuffer; //Field offset: 0x60
	private Vector3[] _initialDirections; //Field offset: 0x68
	private Vector3[] _initialPositions; //Field offset: 0x70
	private Quaternion[] _startRotations; //Field offset: 0x78
	private Quaternion[] _rotationsBuffer; //Field offset: 0x80
	private Single[] _distances; //Field offset: 0x88
	private float _totalDistance; //Field offset: 0x90

	public IReadOnlyList<Transform> Bones
	{
		 get { } //Length: 5
	}

	public Transform Hint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Transform Target
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override float Weight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public LimbIKView() { }

	private void ApplyValues() { }

	private float CosOfAngle(Vector3 from, Vector3 to) { }

	public IReadOnlyList<Transform> get_Bones() { }

	[CompilerGenerated]
	public Transform get_Hint() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Transform get_Target() { }

	[CompilerGenerated]
	public override float get_Weight() { }

	public virtual void ManualUpdate() { }

	private void OnEnable() { }

	private void ResolveHint() { }

	private void ResolveIKOutOfDistance(Vector3 distance) { }

	private void ResolveIKPositions(int iterationsCount) { }

	private void ResolveIKRotations() { }

	[CompilerGenerated]
	public void set_Hint(Transform value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Target(Transform value) { }

	[CompilerGenerated]
	public override void set_Weight(float value) { }

	private void UpdateIK() { }

	private bool ValidateDistance(out int iterationsCount) { }

	private bool ValidateHint() { }

}

