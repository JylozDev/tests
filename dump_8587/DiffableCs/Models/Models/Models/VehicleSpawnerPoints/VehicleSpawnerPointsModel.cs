namespace Models.Models.VehicleSpawnerPoints;

public class VehicleSpawnerPointsModel
{
	private readonly IReadOnlyList<OrientedPoint> _pointsTransforms; //Field offset: 0x10
	private int _pointIndex; //Field offset: 0x18

	public VehicleSpawnerPointsModel(IReadOnlyList<OrientedPoint> pointsTransforms) { }

	public ValueTuple<Vector3, Quaternion> GetPositionAndOrientation() { }

}

