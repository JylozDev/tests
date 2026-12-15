namespace IK;

public class CurvedIKWeightBehaviour : IKWeightBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	private string _motionTimeParameter; //Field offset: 0x30
	[SerializeField]
	private AnimationCurve _weight; //Field offset: 0x38
	private int _parameterHash; //Field offset: 0x40

	public CurvedIKWeightBehaviour() { }

	protected virtual float GetWeight(Animator animator, float normalizedTime) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

