namespace IK;

public class DiscardTransformView : MonoBehaviour
{
	[SerializeField]
	private Transform[] _transforms; //Field offset: 0x20
	private Transform[] _takenTransforms; //Field offset: 0x28
	private Vector3[] _localPositions; //Field offset: 0x30
	private Quaternion[] _localRotations; //Field offset: 0x38

	public DiscardTransformView() { }

	public void Discard() { }

	public void Take() { }

}

