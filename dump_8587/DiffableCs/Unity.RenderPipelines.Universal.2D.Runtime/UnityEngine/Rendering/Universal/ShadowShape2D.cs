namespace UnityEngine.Rendering.Universal;

public abstract class ShadowShape2D
{
	internal enum OutlineTopology : int
	{
		Lines = 0,
		Triangles = 1,
	}

	internal enum WindingOrder : int
	{
		Clockwise = 0,
		CounterClockwise = 1,
	}


	protected ShadowShape2D() { }

	public abstract void GetFlip(out bool flipX, out bool flipY) { }

	public abstract void SetDefaultTrim(float trim) { }

	public abstract void SetFlip(bool flipX, bool flipY) { }

	public abstract void SetShape(NativeArray<Vector3> vertices, NativeArray<Int32> indices, NativeArray<Single> radii, Matrix4x4 transform, WindingOrder windingOrder = 0, bool allowContraction = true, bool createInteriorGeometry = false) { }

	public abstract void SetShape(NativeArray<Vector3> vertices, NativeArray<Int32> indices, OutlineTopology outlineTopology, WindingOrder windingOrder = 0, bool allowContraction = true, bool createInteriorGeometry = false) { }

}

