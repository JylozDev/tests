namespace Models.Models.ShotEvents;

public struct ShotEventData
{
	public ShotEventType Type; //Field offset: 0x0
	public int ShotOwnerEntityId; //Field offset: 0x4
	public PhysicsBodyId ColliderBodyId; //Field offset: 0x8
	public Vector3 SourcePosition; //Field offset: 0x10
	public Vector3 HitPosition; //Field offset: 0x1C

}

