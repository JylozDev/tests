namespace Models.Utils.Extensions.Builder;

[Extension]
public static class BuilderExtensions
{

	public static OrientedPoint BuildOrientedPoint(PlotConstructionSlotDescription plotConstructionSlotDescription, Vector3 worldPosition, Quaternion worldOrientation) { }

	public static OrientedPoint BuildOrientedPoint(OrientedPoint point, Vector3 worldPosition, Quaternion worldOrientation) { }

	public static OrientedPoint BuildOrientedPoint(Vector3 position, Quaternion orientation, Vector3 worldPosition, Quaternion worldOrientation) { }

	[Extension]
	public static IReadOnlyList<Vector3> ToPositions(IReadOnlyList<OrientedPoint> orientedPoints) { }

}

