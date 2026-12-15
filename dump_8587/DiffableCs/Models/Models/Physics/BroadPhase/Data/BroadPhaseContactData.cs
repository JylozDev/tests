namespace Models.Physics.BroadPhase.Data;

public struct BroadPhaseContactData
{
	public PhysicsBodyId BodyId1; //Field offset: 0x0
	public PhysicsBodyId BodyId2; //Field offset: 0x8
	public int Flags; //Field offset: 0x10
	public int ContactPointsPrevCount; //Field offset: 0x14
	public int ContactPointsPrevStartPointer; //Field offset: 0x18
	public int ContactPointsCount; //Field offset: 0x1C
	public int ContactPointsStartPointer; //Field offset: 0x20
	public int ContactCachesCount; //Field offset: 0x24
	public int ContactCachesStartPointer; //Field offset: 0x28

}

