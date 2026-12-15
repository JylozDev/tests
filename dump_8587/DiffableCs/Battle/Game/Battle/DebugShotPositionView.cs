namespace Game.Battle;

public class DebugShotPositionView : MonoBehaviour
{
	private bool _isVisible; //Field offset: 0x20
	private Vector3 _position; //Field offset: 0x24
	private Quaternion _rotation; //Field offset: 0x30
	private TripodDescription _tripod; //Field offset: 0x40
	[SerializeField]
	public float Height; //Field offset: 0x58
	[SerializeField]
	public Vector3 ShoulderOffset; //Field offset: 0x5C
	[SerializeField]
	public float Hand; //Field offset: 0x68
	[SerializeField]
	public bool _useActualData; //Field offset: 0x6C

	public DebugShotPositionView() { }

	private TripodDescription GetDrawTripod() { }

	private Quaternion GetHeading(Quaternion targetRot, Vector3 up) { }

	private void OnDrawGizmos() { }

	public void SetParams(Vector3 position, Quaternion rotation, TripodDescription tripodDescription) { }

	public void SetVisible(bool isVisible) { }

}

