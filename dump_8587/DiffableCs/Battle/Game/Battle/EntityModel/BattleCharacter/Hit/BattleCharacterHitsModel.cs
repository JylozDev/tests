namespace Game.Battle.EntityModel.BattleCharacter.Hit;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Position", "Normal", "Weapon", "ContactHitType", "ContactSurfaceType", "sourceId"})]
public class BattleCharacterHitsModel : TickListDataModel<ValueTuple`6<Vector3, Vector3, WeaponDescription, Int32, Byte, Int32>>
{

	public BattleCharacterHitsModel() { }

}

