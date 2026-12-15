namespace Models.Physics.Manifolds.Tests;

public static class BoxBoxManifoldTest
{
	private static readonly Single[] _position1; //Field offset: 0x0
	public const int MaxContactsCount = 4; //Field offset: 0x0
	private const float _closestLineEps = 1E-06; //Field offset: 0x0
	private static readonly Single[] _rotation1; //Field offset: 0x8
	private static readonly Single[] _size1; //Field offset: 0x10
	private static readonly Single[] _position2; //Field offset: 0x18
	private static readonly Single[] _rotation2; //Field offset: 0x20
	private static readonly Single[] _size2; //Field offset: 0x28
	private static readonly Single[] _p; //Field offset: 0x30
	private static readonly Single[] _pp; //Field offset: 0x38
	private static readonly Single[] _A; //Field offset: 0x40
	private static readonly Single[] _B; //Field offset: 0x48
	private static readonly Single[] _R; //Field offset: 0x50
	private static readonly Single[] _normalC; //Field offset: 0x58
	private static readonly Single[] _pa; //Field offset: 0x60
	private static readonly Single[] _pb; //Field offset: 0x68
	private static readonly Single[] _ua; //Field offset: 0x70
	private static readonly Single[] _ub; //Field offset: 0x78
	private static readonly Single[] _offsetA; //Field offset: 0x80
	private static readonly Single[] _offsetB; //Field offset: 0x88
	private static readonly Single[] _localA; //Field offset: 0x90
	private static readonly Single[] _localB; //Field offset: 0x98
	private static readonly Single[] _contactNormal; //Field offset: 0xA0
	private static readonly Single[] _normal2; //Field offset: 0xA8
	private static readonly Single[] _nr; //Field offset: 0xB0
	private static readonly Single[] _anr; //Field offset: 0xB8
	private static readonly Single[] _center; //Field offset: 0xC0
	private static readonly Single[] _quad; //Field offset: 0xC8
	private static readonly Single[] _rect; //Field offset: 0xD0
	private static readonly Single[] _buffer; //Field offset: 0xD8
	private static readonly Single[] _ret; //Field offset: 0xE0
	private static readonly Single[] _point; //Field offset: 0xE8
	private static readonly Single[] _depth; //Field offset: 0xF0
	private static readonly Single[] _pointInWorld; //Field offset: 0xF8
	private static readonly Single[] _angles; //Field offset: 0x100
	private static readonly Int32[] _avail; //Field offset: 0x108
	private static readonly Int32[] _iret; //Field offset: 0x110
	public static readonly ManifoldTestDelegate<BoxBoxManifoldTestInput> TestDelegate; //Field offset: 0x118

	private static BoxBoxManifoldTest() { }

	private static void AddContactPoint(in Vector3 normalOnBInWorld, in Vector3 pointInWorld, float depth, Single[] position1, Single[] rotation1, byte surfaceType1, Single[] position2, Single[] rotation2, byte surfaceType2, in Span<ManifoldPoint>& manifolds, int manifoldPointIndex) { }

	private static int BoxBoxCollision(Single[] position1, Single[] rotation1, Single[] size1, byte surfaceType1, Single[] position2, Single[] rotation2, Single[] size2, byte surfaceType2, int maxc, in Span<ManifoldPoint>& manifolds) { }

	private static void CreateRotationMatrixByQuaternion(in Quaternion orientation, Single[] rotationMatrix) { }

	private static void CullPoints2(int n, Single[] p, int m, int i0, Int32[] iret) { }

	private static void DiffRotation(Single[] from, Single[] to, Single[] result) { }

	private static float DotMatrixColumnWithMatrixColumn(Single[] matrix1, int columnIndex1, Single[] matrix2, int columnIndex2) { }

	private static float DotWithMatrix3x3Column(Single[] vector, Single[] matrix, int columnIndex) { }

	private static void DotWithMatrix3x3Columns(Single[] vector, Single[] matrix, Single[] result) { }

	private static float DotWithMatrix3x3Row(Single[] vector, Single[] matrix, int rowIndex) { }

	private static void DotWithMatrix3x3Rows(Single[] vector, Single[] matrix, Single[] result) { }

	private static void GetMatrix3x3Column(Single[] matrix, int columnIndex, Single[] result) { }

	private static int IntersectRectQuad2d(Single[] h, Single[] p, Single[] ret) { }

	private static bool SeparatingAxisTest1(float expr1, float expr2, int code, ref float smallestDepth, ref int smallestDepthCode, ref bool smallestDepthInvertNormal) { }

	private static bool SeparatingAxisTest2(float expr1, float expr2, int code, float n1, float n2, float n3, Single[] normalC, ref float smallestDepth, ref int smallestDepthCode, ref bool smallestDepthInvertNormal) { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, float width2, float height2, float length2, byte surfaceType2, float margin2, int maxc, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in BoxBoxManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

}

