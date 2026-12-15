namespace Game.Battle.Cars;

public class SkidTrail : MonoBehaviour
{
	[SerializeField]
	private TrailRenderer _trailRenderer; //Field offset: 0x20

	public SkidTrail() { }

	public void ClearTrail() { }

	public void SetActiveTrail(bool isActive) { }

	public void SetLocalPosition(Vector3 position) { }

	public void SetParent(Transform parent) { }

}

