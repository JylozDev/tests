namespace Models.Systems;

public class CharacterControllerVerticalExtraVelocityChangedSystem : IUpdateSystem
{
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x10
	private readonly IEventsSet<CharacterControllerAirVelocityYChangedEvent> _airVelocityYChangeEvents; //Field offset: 0x18

	public CharacterControllerVerticalExtraVelocityChangedSystem(PhysicsBodiesModel physicsBodiesModel, IEventsSet<CharacterControllerAirVelocityYChangedEvent> airVelocityYChangeEvents) { }

	private static void FallDamageHandle(BattleCharacterModel battleCharacterModel, ref CharacterControllerAirVelocityYChangedEvent eventData) { }

	private static void HandleEvent(BattleCharacterModel battleCharacterModel, ref CharacterControllerAirVelocityYChangedEvent eventData) { }

	private static void TryStartTrackFallDamage(BattleCharacterModel battleCharacterModel, ref CharacterControllerAirVelocityYChangedEvent eventData) { }

	private static void TryStopTrackFallDamage(BattleCharacterModel battleCharacterModel, ref CharacterControllerAirVelocityYChangedEvent eventData) { }

	public override void Update(ITick tick) { }

}

