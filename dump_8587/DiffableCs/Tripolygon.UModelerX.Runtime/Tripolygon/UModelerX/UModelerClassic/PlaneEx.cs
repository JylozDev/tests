namespace Tripolygon.UModelerX.UModelerClassic;

public class PlaneEx
{
	public Vector3 normal_; //Field offset: 0x10
	public float distance_; //Field offset: 0x1C

	public PlaneEx() { }

	private Matrix4x4Ex GetBasis() { }

	public Vector2 ToPlaneCoord(Vector3 pos) { }

	public Vector3 ToPlaneCoord3D(Vector3 pos) { }

}

