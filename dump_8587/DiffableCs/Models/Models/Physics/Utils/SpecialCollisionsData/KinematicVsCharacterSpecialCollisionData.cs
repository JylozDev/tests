namespace Models.Physics.Utils.SpecialCollisionsData;

public struct KinematicVsCharacterSpecialCollisionData
{
	public KinematicObjectsControllerModel KinematicObjectsController; //Field offset: 0x0
	public KinematicObjectModel KinematicObject; //Field offset: 0x8
	public PhysicsBodyId CharacterBodyId; //Field offset: 0x10
	public int BroadPhaseContactId; //Field offset: 0x18
	public bool Inverted; //Field offset: 0x1C

}

