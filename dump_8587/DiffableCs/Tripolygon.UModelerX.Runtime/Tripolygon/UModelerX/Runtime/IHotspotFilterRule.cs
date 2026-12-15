namespace Tripolygon.UModelerX.Runtime;

public interface IHotspotFilterRule
{
	internal enum Rotation : int
	{
		None = 0,
		Up = 1,
		Left = 2,
		Right = 4,
		Down = 8,
		All = 15,
	}


	public bool Filtered(AABB aabb, Vector3[] planePos, Vector2[] planeUV, Int32[] outlineIndices, PlaneEx plane, ref Rotation allowRotation, ref float priorty) { }

	public Rotation GetRotation(PlaneEx plane) { }

}

