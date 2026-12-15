namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sprintModel", "moveDirectionModel", "character", "battleCharacterDamageZone"})]
public class StopSprintSystem : System<ValueTuple`4<SprintModel, IMoveDirectionModel, CharacterControllerModel, BattleCharacterDamageZoneModel>>
{

	public StopSprintSystem() { }

	private bool ShouldStopSprint(IMoveDirectionModel moveDirectionModel, CharacterControllerModel character, BattleCharacterDamageZoneModel battleCharacterDamageZone) { }

	protected virtual void Tick(ITick tick) { }

}

