namespace IK;

public class ManualBehaviourOrder : MonoBehaviour
{
	[SerializeField]
	private List<ManualBehaviour> _order; //Field offset: 0x20

	public IReadOnlyList<ManualBehaviour> Order
	{
		 get { } //Length: 5
	}

	public ManualBehaviourOrder() { }

	public IReadOnlyList<ManualBehaviour> get_Order() { }

	public void ManualUpdate() { }

}

