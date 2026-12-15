namespace IK;

public class ParameterIKWeightBehavior : IKWeightBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	private string _weightParameter; //Field offset: 0x30
	private int _parameterHash; //Field offset: 0x38

	public ParameterIKWeightBehavior() { }

	protected virtual float GetWeight(Animator animator, float normalizedTime) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

