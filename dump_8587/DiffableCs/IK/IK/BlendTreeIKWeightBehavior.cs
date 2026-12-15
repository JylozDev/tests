namespace IK;

public class BlendTreeIKWeightBehavior : IKWeightBehaviour
{
	[SerializeField]
	private TreeWeightSource _source; //Field offset: 0x30

	public BlendTreeIKWeightBehavior() { }

	protected virtual float GetWeight(Animator animator, float normalizedTime) { }

}

