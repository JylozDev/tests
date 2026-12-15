namespace Game.Battle.EntityModel.BattleCharacter.Hit;

public class CharacterHitData
{
	public long TickIndex; //Field offset: 0x10
	public int EntityId; //Field offset: 0x18
	public Vector3 PositionDiff; //Field offset: 0x1C

	public CharacterHitData(long tickIndex, int entityId, Vector3 positionDiff) { }

}

