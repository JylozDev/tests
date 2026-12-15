namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "transform", "knockdown", "battleCharacterDamageZone"})]
public class CharacterControllerImpulseVelocitySystem : System<ValueTuple`4<CharacterControllerModel, ITransformModel, KnockdownModel, BattleCharacterDamageZoneModel>>
{

	public CharacterControllerImpulseVelocitySystem() { }

	protected virtual void Tick(ITick tick) { }

}

