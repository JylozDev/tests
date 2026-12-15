namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "battleCharacterDamageZone"})]
public class CharacterControllerAirTriggersSystem : System<ValueTuple`2<CharacterControllerModel, BattleCharacterDamageZoneModel>>
{

	public CharacterControllerAirTriggersSystem() { }

	private static bool IsDamageZoneEffectWithVelocityModifier(DamageZoneEffectDescription damageZoneEffect) { }

	private static bool ShouldUpdateAirVelocity(BattleCharacterDamageZoneModel battleCharacterDamageZone) { }

	protected virtual void Tick(ITick tick) { }

}

