namespace Models.CharacterController;

public struct CharacterControllerAirVelocityYChangedEvent
{
	public PhysicsBodyId BodyId; //Field offset: 0x0
	public float OldAirVelocityY; //Field offset: 0x8
	public float NewAirVelocityY; //Field offset: 0xC
	public bool WaterSoftCollisionCorrection; //Field offset: 0x10

}

