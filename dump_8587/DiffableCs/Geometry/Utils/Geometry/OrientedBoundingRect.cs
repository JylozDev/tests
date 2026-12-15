namespace Utils.Geometry;

[IsReadOnly]
public struct OrientedBoundingRect
{
	public readonly float2 Position; //Field offset: 0x0
	public readonly float2 HalfSize; //Field offset: 0x8
	public readonly float2 AxisX; //Field offset: 0x10
	public readonly float2 AxisY; //Field offset: 0x18

	public OrientedBoundingRect(float2 position, quaternion rotation, float2 halfSize) { }

	public void DrawUsingGizmos(float positionY = 0, float sizeY = 1) { }

	private float4 GetBoundingRect() { }

	private float2 GetInterval(float2 axis, ReadOnlySpan<float2> vertex) { }

	private void GetVertices(Span<float2> vertices) { }

	public bool Intersects(float2 rectMin, float2 rectMax) { }

	private bool OverlapOnAxis(float2 axis, ReadOnlySpan<float2> vertices1, ReadOnlySpan<float2> vertices2) { }

}

