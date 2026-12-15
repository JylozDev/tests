namespace Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Data;

public struct PhysicsDebugManifoldPointData
{
	public Vector3 WorldPositionOnA; //Field offset: 0x0
	public Vector3 WorldPositionOnB; //Field offset: 0xC
	public Vector3 LocalPositionOnA; //Field offset: 0x18
	public Vector3 LocalPositionOnB; //Field offset: 0x24
	public Vector3 WorldNormalOnB; //Field offset: 0x30
	public Vector3 LocalNormalOnA; //Field offset: 0x3C
	public Vector3 LocalNormalOnB; //Field offset: 0x48
	public float Distance; //Field offset: 0x54
	public byte SurfaceTypeOnA; //Field offset: 0x58
	public byte SurfaceTypeOnB; //Field offset: 0x59
	public Color ColorA; //Field offset: 0x5C
	public Color ColorB; //Field offset: 0x6C

}

