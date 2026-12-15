namespace Tripolygon.UModelerX.Runtime;

public struct UMXTRS
{
	private static Quaternion QuaternionInValid; //Field offset: 0x0
	[SerializeField]
	public Vector3 position; //Field offset: 0x0
	[SerializeField]
	public Quaternion rotation; //Field offset: 0xC
	[SerializeField]
	public Vector3 scale; //Field offset: 0x1C

	private static UMXTRS() { }

	public UMXTRS(Transform inTransform) { }

	public UMXTRS(Vector3 position, Quaternion rotation, Vector3 scale) { }

	public Matrix4x4 GetLocalToWorldMatrix() { }

	public void GetTransformData(Transform inTransform) { }

	public void GetTransformData(Matrix4x4 inMatrix) { }

	public void GetTransformLocalData(Transform inTransform) { }

	public Matrix4x4 GetWorldToLocalMatrix() { }

	public bool IsValid() { }

	public void SetTransformData(Transform outTransform) { }

	public void SetTransformLocalData(Transform outTransform) { }

}

