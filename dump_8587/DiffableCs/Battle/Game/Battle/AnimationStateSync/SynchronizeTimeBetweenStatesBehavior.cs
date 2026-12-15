namespace Game.Battle.AnimationStateSync;

public class SynchronizeTimeBetweenStatesBehavior : StateMachineBehaviour, ISerializationCallbackReceiver
{
	private enum Endpoint : int
	{
		Sender = 0,
		Receiver = 1,
	}

	private enum InitializeState : int
	{
		NotInited = 0,
		InitFailed = 1,
		InitSuccess = 2,
	}

	[SerializeField]
	private Layer _layer; //Field offset: 0x18
	[SerializeField]
	private Endpoint _endpoint; //Field offset: 0x1C
	[SerializeField]
	private string _speedMultiplierParam; //Field offset: 0x20
	[Range(0, 1)]
	[SerializeField]
	private float _speedCoeff; //Field offset: 0x28
	private AnimationStateSyncSender _sender; //Field offset: 0x30
	private AnimationStateSyncReceiver _receiver; //Field offset: 0x38
	private InitializeState _state; //Field offset: 0x40
	private int _mult; //Field offset: 0x44

	public SynchronizeTimeBetweenStatesBehavior() { }

	[Conditional("DEBUG")]
	private void LogFailReceiver(Animator animator) { }

	[Conditional("DEBUG")]
	private void LogFailSender(Animator animator) { }

	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	private void TryInit(Animator animator) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

