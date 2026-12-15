namespace Game.Battle.Markers.Views;

public abstract class MarkerTransformView : MonoBehaviour
{

	protected MarkerTransformView() { }

	public abstract void SetLocalScale(float value) { }

	public abstract void SetPosition(Vector3 value) { }

	public abstract void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }

	public abstract void SetRotation(Quaternion value) { }

}

