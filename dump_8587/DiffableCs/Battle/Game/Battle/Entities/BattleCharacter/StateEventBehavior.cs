namespace Game.Battle.Entities.BattleCharacter;

public class StateEventBehavior : StateMachineBehaviour
{
	private struct CustomEvent
	{
		public Event Event; //Field offset: 0x0
		public float NormalizedTime; //Field offset: 0x4

	}

	[SerializeField]
	private State _state; //Field offset: 0x18
	[SerializeField]
	private bool _registerStateOnlyIfWeightGreaterThanZero; //Field offset: 0x1C
	[SerializeField]
	private List<CustomEvent> _customEvents; //Field offset: 0x20
	[SerializeField]
	private string _motionTime; //Field offset: 0x28
	private AnimationStateAssistant _assistant; //Field offset: 0x30
	private bool _isInited; //Field offset: 0x38
	private bool _isEntered; //Field offset: 0x39
	private float _lastUpdateNT; //Field offset: 0x3C
	private int _motionTimeParam; //Field offset: 0x40

	public StateEventBehavior() { }

	private float GetNormalizedTime(Animator animator, AnimatorStateInfo stateInfo) { }

	private void Initialize(Animator animator) { }

	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	public virtual void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

}

