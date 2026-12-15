namespace Game.Battle.Entities.Car;

public class CustomScaleConstraint : MonoBehaviour
{
	public Transform target; //Field offset: 0x20
	public Vector3 scaleFactor; //Field offset: 0x28
	private Vector3 initialScale; //Field offset: 0x34
	private Vector3 initialLocalPosition; //Field offset: 0x40

	public CustomScaleConstraint() { }

	private void Start() { }

	private void Update() { }

}

