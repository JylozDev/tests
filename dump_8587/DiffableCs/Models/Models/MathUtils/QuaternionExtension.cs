namespace Models.MathUtils;

[Extension]
public static class QuaternionExtension
{

	public static Vector3 CalculateQuaternionBasisX(in Quaternion q) { }

	public static Vector3 CalculateQuaternionBasisY(in Quaternion q) { }

	public static Vector3 CalculateQuaternionBasisZ(in Quaternion q) { }

	public static Quaternion CalculateQuaternionFromEulerDegree(float x, float y, float z) { }

	public static Quaternion CalculateQuaternionFromEulerRad(float x, float y, float z) { }

	public static Quaternion CalculateQuaternionFromYaw(float yaw) { }

	public static float CalculateVectorXOnBasis(in Vector3 vector, in Quaternion basisQuaternion) { }

	public static float CalculateVectorYOnBasis(in Vector3 vector, in Quaternion basisQuaternion) { }

	public static float CalculateVectorZOnBasis(in Vector3 vector, in Quaternion basisQuaternion) { }

	public static Quaternion Diff(in Quaternion a, in Quaternion b) { }

	public static Vector3 GetEulerFromQuaternion(in Quaternion q) { }

	public static bool IsFinite(in Quaternion q) { }

	public static bool IsNormalized(in Quaternion q) { }

	public static bool IsValidOrientation(in Quaternion q) { }

	public static void LerpUnclamped(in Quaternion a, in Quaternion b, float t, out Quaternion result) { }

	public static void QuaternionCopy(Single[] fromData, int fromPointer, Single[] toData, int toPointer) { }

	public static void QuaternionMultiplication(ReadOnlySpan<Single> data1, ReadOnlySpan<Single> data2, Span<Single> resultData) { }

	public static Quaternion RotationTo(in Vector3 a, in Vector3 b, float eps) { }

	[Extension]
	public static Quaternion ToQuaternion(Vector4 v) { }

	[Extension]
	public static Vector4 ToVector4(Quaternion q) { }

	public static void TransformVectorByQuaternion(ReadOnlySpan<Single> vectorData, ReadOnlySpan<Single> quaternionData, Span<Single> resultData) { }

	public static float YawFromQuaternion(float x, float y, float z, float w) { }

}

