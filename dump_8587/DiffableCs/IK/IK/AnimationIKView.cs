namespace IK;

public class AnimationIKView : ManualBehaviour, ITransformSource
{
	[SerializeField]
	private DistancesIKView _distances; //Field offset: 0x20
	[SerializeField]
	public Transform _target; //Field offset: 0x28
	[SerializeField]
	public Transform[] _bones; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private string <Name>k__BackingField; //Field offset: 0x38
	private readonly AnimationPlayQueue _playQueue; //Field offset: 0x40
	private readonly Dictionary<Int32, Transform> _transformByHash; //Field offset: 0x48
	private readonly Dictionary<Transform, Int32> _hashByTransform; //Field offset: 0x50
	private readonly List<ValueTuple`2<Int32, Transform>> _applyingOrder; //Field offset: 0x58
	private bool _hasDistances; //Field offset: 0x60

	private override List<ValueTuple`2<Int32, Transform>> IK.ITransformSource.AnimatedTransformsOrder
	{
		private get { } //Length: 5
	}

	private override Transform IK.ITransformSource.Target
	{
		private get { } //Length: 5
	}

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AnimationIKView() { }

	private void Awake() { }

	private void Evaluate() { }

	[CompilerGenerated]
	public string get_Name() { }

	private override List<ValueTuple`2<Int32, Transform>> IK.ITransformSource.get_AnimatedTransformsOrder() { }

	private override Transform IK.ITransformSource.get_Target() { }

	private override bool IK.ITransformSource.TryGetTransformByHash(int hash, out Transform transform) { }

	public virtual void ManualUpdate() { }

	public void ManualUpdate(float deltaTime) { }

	public void Play(AnimationIKClip clip) { }

	public void PlayWithTimeOffset(AnimationIKClip clip, float timeOffset) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	public void SetDistances(DistancesIKView distancesIKView) { }

	public void Stop() { }

	public void Validate() { }

}

