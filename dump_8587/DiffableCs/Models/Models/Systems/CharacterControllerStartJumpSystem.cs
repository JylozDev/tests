namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "jumpInput", "battleCharacterDamageZone"})]
public class CharacterControllerStartJumpSystem : System<ValueTuple`3<CharacterControllerModel, IEventModel, BattleCharacterDamageZoneModel>>
{
	private const float _eps = 1E-05; //Field offset: 0x0
	private const float _castRadiusEps = 0,01; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0x40

	public CharacterControllerStartJumpSystem(PhysicsSceneModel physicsSceneModel, SphereCastModel sphereCastModel) { }

	private ValueTuple<Single, Single, Single> CalculateCastParams(PhysicsCharacterConfig config, float capsuleLength, float capsuleRadius) { }

	private void ClearEvents(CharacterControllerModel character) { }

	private bool IsFreeSpaceAbove(CharacterControllerModel character) { }

	private bool IsJumpBlockedByDamageZone(BattleCharacterDamageZoneModel battleCharacterDamageZone) { }

	protected virtual void Tick(ITick tick) { }

}

