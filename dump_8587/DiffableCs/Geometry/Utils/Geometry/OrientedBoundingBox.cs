namespace Utils.Geometry;

[IsReadOnly]
public struct OrientedBoundingBox
{
	private const float _axisEpsilonSq = 1E-12; //Field offset: 0x0
	private const float _intervalEpsilon = 1E-06; //Field offset: 0x0
	[CompilerGenerated]
	private readonly float3 <Position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly float3 <HalfSize>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly float3 <AxisX>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float3 <AxisY>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float3 <AxisZ>k__BackingField; //Field offset: 0x30

	public float3 AxisX
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float3 AxisY
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float3 AxisZ
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float3 HalfSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	private float Magnitude
	{
		private get { } //Length: 62
	}

	public float3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 18
	}

	private quaternion Rotation
	{
		private get { } //Length: 126
	}

	public OrientedBoundingBox(Transform transform, BoxCollider boxCollider) { }

	public OrientedBoundingBox(Transform transform, Bounds meshBounds) { }

	public OrientedBoundingBox(Bounds bounds) { }

	public OrientedBoundingBox(float3 position, quaternion rotation, float3 scale) { }

	public OrientedBoundingBox(Transform transform, OrientedBoundingBoxData data) { }

	public OrientedBoundingBox(Transform transform) { }

	public OrientedBoundingBox(OrientedBoundingBoxData data) { }

	public OrientedBoundingBox(TransformAccess transform, OrientedBoundingBoxData data) { }

	private float3 Axis(int id) { }

	private static void CalculateTransformedAxesAndHalfSize(float4x4 localToWorld, quaternion transformRotation, quaternion dataRotation, float3 dataScale, out float3 halfSize, out float3 axisX, out float3 axisY, out float3 axisZ) { }

	public float4x4 CalculateTRS() { }

	public bool Contains(float3 point) { }

	public void DrawUsingGizmos(Color color) { }

	public void DrawUsingGizmos() { }

	public bool Encapsulates(OrientedBoundingBox obb) { }

	private bool Encapsulates(ReadOnlySpan<float3> obb2Vertices) { }

	[CompilerGenerated]
	public float3 get_AxisX() { }

	[CompilerGenerated]
	public float3 get_AxisY() { }

	[CompilerGenerated]
	public float3 get_AxisZ() { }

	[CompilerGenerated]
	public float3 get_HalfSize() { }

	private float get_Magnitude() { }

	[CompilerGenerated]
	public float3 get_Position() { }

	private quaternion get_Rotation() { }

	private float2 GetInterval(float3 axis, ReadOnlySpan<float3> vertex) { }

	private float2 GetInterval(float3 a, float3 b, float3 c, float3 axis) { }

	public float GetMaxYWS() { }

	private void GetVertices(Span<float3> obbVertices) { }

	public bool Intersects(OrientedBoundingBox obb2, out float factorOfIntersection) { }

	public bool Intersects(OrientedBoundingBox obb2) { }

	public bool Intersects(float3 a, float3 b, float3 c) { }

	private static quaternion NormalizeQuaternion(quaternion quaternion) { }

	private bool OverlapOnAxis(float3 axis, ReadOnlySpan<float3> obbVertices, ReadOnlySpan<float3> obb2Vertices, out float2 obbInterval, out float2 obb2Interval) { }

	private bool OverlapOnAxis(float3 axis, float3 a, float3 b, float3 c, ReadOnlySpan<float3> obbVertices) { }

	public Bounds ToBounds() { }

}

