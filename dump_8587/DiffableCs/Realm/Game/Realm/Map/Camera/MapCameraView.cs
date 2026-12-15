namespace Game.Realm.Map.Camera;

public class MapCameraView : MonoBehaviour
{
	[SerializeField]
	private Transform _transform; //Field offset: 0x20

	public MapCameraView() { }

	public void SetPosition(Vector3 lookPosition, float distance) { }

}

