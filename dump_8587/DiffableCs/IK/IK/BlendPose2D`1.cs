namespace IK;

public abstract class BlendPose2D : PoseBone<T>, ISerializationCallbackReceiver, IBlendingPose<T>, IBlendingPose
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<PoseBone`1<T>, Boolean> <>9__13_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <ExtractBlendingComponents>b__13_0(PoseBone<T> x) { }

	}

	private const int _itemSize = 3; //Field offset: 0x0
	private const float _eps = 0,0001; //Field offset: 0x0
	[SerializeField]
	private List<PoseBone`1<T>> _poseBones; //Field offset: 0x0
	[SerializeField]
	private List<Vector2> _positions; //Field offset: 0x0
	[SerializeField]
	private BlendArg _arg1; //Field offset: 0x0
	[SerializeField]
	private BlendArg _arg2; //Field offset: 0x0
	private readonly List<IBlendingPose`1<T>> _underlyingBlendingPoses; //Field offset: 0x0
	private Single[] _distancesBetweenPoints; //Field offset: 0x0
	private Single[] _weights; //Field offset: 0x0
	private int _count; //Field offset: 0x0
	private Thread _mainThread; //Field offset: 0x0

	protected BlendPose2D`1() { }

	private void CalculateDistances() { }

	private void CalculateWeights(float px, float py) { }

	private void ExtractBlendingComponents() { }

	private T GetDataFromSource(int index, BlendArgs blendArgs) { }

	private override bool IK.IBlendingPose.RecalculateData(BlendArgs blendArgs) { }

	private override T IK.IBlendingPose<T>.GetData(BlendArgs blendArgs) { }

	private bool IsArgsChanged(BlendArgs blendArgs, int instanceId, out float x, out float y, out int hash) { }

	protected abstract T Multiply(T data, float multiplier) { }

	private void OnValidate() { }

	private T RecalculateOwnData(BlendArgs blendArgs) { }

	protected abstract T Sum(T x, T y) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

