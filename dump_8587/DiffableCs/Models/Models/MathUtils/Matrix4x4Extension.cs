namespace Models.MathUtils;

public static class Matrix4x4Extension
{

	public static void CreateIdentity(in Span<Single>& result) { }

	public static void CreateRotationMatrixAxisY(float angleRad, in Span<Single>& result) { }

	public static void CreateSurfaceRotationMatrix(float surfaceNormalX, float surfaceNormalY, float surfaceNormalZ, float rightVectorX, float rightVectorY, float rightVectorZ, in Span<Single>& result) { }

	public static void CreateTransformMatrix(in Vector3 position, in Quaternion orientation, in Span<Single>& result) { }

	public static Vector3 GetBasisByIndex(in Span<Single>& transformMatrix, int index) { }

	public static void GetBasisByIndex(in Span<Single>& transformMatrix, int index, out float x, out float y, out float z) { }

	public static Vector3 GetBasisX(in Span<Single>& transformMatrix) { }

	public static Vector3 GetBasisY(in Span<Single>& transformMatrix) { }

	public static Vector3 GetBasisZ(in Span<Single>& transformMatrix) { }

	public static void GetPosition(in Span<Single>& transformMatrix, out float x, out float y, out float z) { }

	public static Vector3 GetPosition(in Span<Single>& transformMatrix) { }

	public static void InverseTransform(in Span<Single>& transformMatrix, in Span<Single>& result) { }

	public static void InverseTransform(in Span<Single>& transformMatrix) { }

	public static void Multiply(in Span<Single>& a, in Span<Single>& b, in Span<Single>& result) { }

	public static void ProjectVectorOnXZ(float vectorX, float vectorY, float vectorZ, in Span<Single>& transformMatrix, out float projectionVectorX, out float projectionVectorY, out float projectionVectorZ) { }

	public static void Transform1to2(in Span<Single>& transformMatrix1, in Span<Single>& transformMatrix2, in Span<Single>& result) { }

	public static void TransformDirection(float directionX, float directionY, float directionZ, in Span<Single>& transformMatrix, out float resultX, out float resultY, out float resultZ) { }

	public static Vector3 TransformDirection(in Vector3 direction, in Span<Single>& transformMatrix) { }

	public static Vector3 TransformDirectionLocalToWorld(in Vector3 localDirection, in Span<Single>& transformMatrix) { }

	public static void TransformDirectionLocalToWorld(float localDirectionX, float localDirectionY, float localDirectionZ, in Span<Single>& transformMatrix, out float worldDirectionX, out float worldDirectionY, out float worldDirectionZ) { }

	public static Vector3 TransformDirectionWorldToLocal(in Vector3 worldDirection, in Span<Single>& transformMatrix) { }

	public static void TransformDirectionWorldToLocal(float worldDirectionX, float worldDirectionY, float worldDirectionZ, in Span<Single>& transformMatrix, out float localDirectionX, out float localDirectionY, out float localDirectionZ) { }

	public static void TransformPoint(float pointX, float pointY, float pointZ, in Span<Single>& transformMatrix, out float resultX, out float resultY, out float resultZ) { }

	public static Vector3 TransformPoint(in Vector3 point, in Span<Single>& transformMatrix) { }

	public static Vector3 TransformPointLocalToWorld(in Vector3 localPoint, in Span<Single>& transformMatrix) { }

	public static void TransformPointLocalToWorld(float localPointX, float localPointY, float localPointZ, in Span<Single>& transformMatrix, out float worldPointX, out float worldPointY, out float worldPointZ) { }

	public static Vector3 TransformPointWorldToLocal(in Vector3 worldPoint, in Span<Single>& transformMatrix) { }

	public static void TransformPointWorldToLocal(float worldPointX, float worldPointY, float worldPointZ, in Span<Single>& transformMatrix, out float localPointX, out float localPointY, out float localPointZ) { }

}

