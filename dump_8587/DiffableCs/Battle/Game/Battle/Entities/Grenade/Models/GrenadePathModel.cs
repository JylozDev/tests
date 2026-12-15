namespace Game.Battle.Entities.Grenade.Models;

public class GrenadePathModel
{
	public Vector3[] SourcePoints; //Field offset: 0x10
	public Nullable<Vector3> CollisionPoint; //Field offset: 0x18
	public int SourceCount; //Field offset: 0x28
	public bool IsActive; //Field offset: 0x2C
	public int MaxIterations; //Field offset: 0x30

	public GrenadePathModel() { }

	private static Vector3 OrthogonalProjection(Vector3 line, Vector3 point) { }

	private static float ProcessIntencityStep(float step) { }

	public static void UpdateTrailPoints(Vector3[] sourcePoints, int sourceCount, Vector3[] pathPoints, float intensityStep, float rangeStep, float easingWidth, int iterations) { }

}

