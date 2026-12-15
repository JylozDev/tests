namespace Models.MathUtils;

public static class VectorExtension
{

	public static Vector3 Abs(Vector3 vector) { }

	public static float3 CalculatePlaneTangentByNormal(in float3 normal) { }

	public static void CalculatePlaneTangentsByNormal(in Vector3 normal, out Vector3 tangent1, out Vector3 tangent2) { }

	public static void Copy(Single[] from, Single[] to) { }

	public static float Dot(Single[] vector1, int pointer1, Single[] vector2, int pointer2) { }

	public static float DotWithMatrix3x3Column(Single[] vector, int vectorPointer, Single[] matrix, int matrixPointer, int columnIndex) { }

	public static float DotWithMatrix3x3Row(Single[] vector, int vectorPointer, Single[] matrix, int matrixPointer, int rowIndex) { }

	public static float GetAngle(in float3 xAxis, in float3 yAxis, in float3 v) { }

	public static float GetAngle(in Vector3 xAxis, in Vector3 yAxis, in Vector3 v) { }

	public static bool IsFinite(in Vector3 v) { }

	public static void MultiplyByScalar(Single[] vector, float scalar, Single[] result) { }

	public static void MultiplyByScalar(Span<Single> vector, float scalar) { }

	public static Vector3 ProjectOldVelocityToNewGround(in Vector3 oldVelocity, in Vector3 groundNormal) { }

	public static void Sub(Single[] vector1, Single[] vector2, Single[] result) { }

	public static void Sub(Single[] vector1, int pointer1, Single[] vector2, int pointer2, Single[] result, int resultPointer) { }

	public static void Sum(Single[] vector1, Single[] vector2, Single[] result) { }

	public static void Sum(ReadOnlySpan<Single> vector1, ReadOnlySpan<Single> vector2, Span<Single> result) { }

	public static Quaternion ToRotation(Vector3 direction) { }

}

