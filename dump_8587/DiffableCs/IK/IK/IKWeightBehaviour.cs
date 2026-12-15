namespace IK;

public abstract class IKWeightBehaviour : StateMachineBehaviour
{
	private static int Empty; //Field offset: 0x0
	[SerializeField]
	private TargetIK _layer; //Field offset: 0x18
	private ISetIKWeight _ikWeightManager; //Field offset: 0x20
	private bool _isInited; //Field offset: 0x28

	private static IKWeightBehaviour() { }

	protected IKWeightBehaviour() { }

	protected abstract float GetWeight(Animator animator, float normalizedTime) { }

	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

}

