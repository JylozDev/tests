namespace Game.Battle.Markers.Markers3D.View.Components;

public class TransformMarker3DViewComponent : MarkerTransformView
{
	private Transform _transform; //Field offset: 0x20

	public TransformMarker3DViewComponent() { }

	private void Awake() { }

	public virtual void SetLocalScale(float value) { }

	public virtual void SetPosition(Vector3 value) { }

	public virtual void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }

	public virtual void SetRotation(Quaternion value) { }

}

