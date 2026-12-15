namespace IK;

public class PersistentIKWeightBehaviour : IKWeightBehaviour
{
	[SerializeField]
	private int _weight; //Field offset: 0x30

	public PersistentIKWeightBehaviour() { }

	protected virtual float GetWeight(Animator animator, float normalizedTime) { }

}

