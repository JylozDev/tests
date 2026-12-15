namespace Game.Battle.AnimationRandomizer;

public class AnimationRandomizer : StateMachineBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	private AnimationRandomizerSettings _randomizerSettings; //Field offset: 0x18
	[SerializeField]
	private string _indexParameterName; //Field offset: 0x20
	private int _indexHash; //Field offset: 0x28
	private float _oldNt; //Field offset: 0x2C

	public AnimationRandomizer() { }

	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	private void SetNewIndex(Animator animator) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

