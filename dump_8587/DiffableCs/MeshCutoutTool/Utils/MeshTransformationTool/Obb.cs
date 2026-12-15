namespace Utils.MeshTransformationTool;

[IsReadOnly]
public struct Obb
{
	private readonly Vector3 _center; //Field offset: 0x0
	private readonly Vector3 _halfSize; //Field offset: 0xC
	private readonly Vector3 _axisX; //Field offset: 0x18
	private readonly Vector3 _axisY; //Field offset: 0x24
	private readonly Vector3 _axisZ; //Field offset: 0x30

	public Obb(Vector3 center, Vector3 size, Vector3 axisX, Vector3 axisY, Vector3 axisZ) { }

	public Obb(Transform transform, Vector3 size) { }

	public Obb(Vector3 position, Quaternion orientation, Vector3 size) { }

	public Obb(Matrix4x4 transform, Vector3 size) { }

	public bool Contains(in Vector3 point) { }

}

