namespace Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Data;

public struct PhysicsDebugManifoldData
{
	[HideInInspector]
	public PhysicsLinkedListData<PhysicsDebugManifoldPointData> ManifoldPoints; //Field offset: 0x0
	[Space]
	public Vector3[] ManifoldPointsPositionA; //Field offset: 0x8
	public Vector3[] ManifoldPointsPositionB; //Field offset: 0x10
	public Single[] ManifoldPointsPositionDepth; //Field offset: 0x18
	public Vector3[] ManifoldPointsLinearVelocity; //Field offset: 0x20

}

