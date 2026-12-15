namespace Models.MathUtils;

public static class Matrix3x3Extension
{

	public static void Copy(in Span<Single>& source, in Span<Single>& destination) { }

	public static void CreateDiagonal(in Span<Single>& result, float value0, float value1, float value2) { }

	public static void CreateRotationMatrixByQuaternion(in Quaternion orientation, in Span<Single>& result) { }

	public static void CreateScale(in Span<Single>& result, float scale) { }

	public static void Inverse(in Span<Single>& matrix, in Span<Single>& result) { }

	public static void MultiplyAxBxAT(in Span<Single>& a, in Span<Single>& b, in Span<Single>& result) { }

	public static void MultiplyByScalar(in Span<Single>& source, float scalar, in Span<Single>& destination) { }

	public static void SetZero(in Span<Single>& matrix) { }

	public static void Sum(in Span<Single>& destination, in Span<Single>& source) { }

}

