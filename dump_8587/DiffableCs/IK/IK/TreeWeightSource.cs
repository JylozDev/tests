namespace IK;

internal class TreeWeightSource : ISerializationCallbackReceiver
{
	[SerializeField]
	private SourceType _sourceType; //Field offset: 0x10
	[SerializeField]
	private float _value; //Field offset: 0x14
	[SerializeField]
	private AnimationCurve _curve; //Field offset: 0x18
	[SerializeField]
	private Blend _blendType; //Field offset: 0x20
	[SerializeField]
	private string _blendParameterX; //Field offset: 0x28
	[SerializeField]
	private string _blendParameterY; //Field offset: 0x30
	[SerializeField]
	private List<Single> _blendPositions1dim; //Field offset: 0x38
	[SerializeField]
	private List<Vector2> _blendPositions2dim; //Field offset: 0x40
	[SerializeField]
	private List<TreeWeightSource> _blendSources; //Field offset: 0x48
	private int _x; //Field offset: 0x50
	private int _y; //Field offset: 0x54
	private List<Single> _values; //Field offset: 0x58
	private FloatCartesianBlend2D _blender2D; //Field offset: 0x60
	private FloatBlend1D _blender1D; //Field offset: 0x68

	public TreeWeightSource() { }

	public float GetWeight(Animator animator, float normalizedTime) { }

	private void MapNodesIntoValues(List<Single> values, List<TreeWeightSource> nodes, Animator animator, float normalizedTime) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

