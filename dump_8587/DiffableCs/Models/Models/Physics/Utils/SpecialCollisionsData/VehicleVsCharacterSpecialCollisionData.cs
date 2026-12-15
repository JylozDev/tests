namespace Models.Physics.Utils.SpecialCollisionsData;

public struct VehicleVsCharacterSpecialCollisionData
{
	public VehicleModel Vehicle; //Field offset: 0x0
	public BattleCharacterModel BattleCharacter; //Field offset: 0x8
	public int BroadPhaseContactId; //Field offset: 0x10
	public bool Inverted; //Field offset: 0x14

}

