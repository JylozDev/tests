namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterSpineAdaptationViewUpdater : LODUpdater
{
	private readonly SpineAdaptationManualBehavior _spineAdaptationManualBehavior; //Field offset: 0x18
	private readonly ItemActionProcessModel _itemActionProcess; //Field offset: 0x20
	private readonly MeleeAttackModel _meleeAttackModel; //Field offset: 0x28
	private readonly BreakColliderModel _breakColliderModel; //Field offset: 0x30
	private readonly CharacterCrouchModel _crouch; //Field offset: 0x38
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x40
	private readonly SpineAdaptationViewDescription _spineAdaptationViewDescription; //Field offset: 0x48

	public CharacterSpineAdaptationViewUpdater(SpineAdaptationManualBehavior spineAdaptationManualBehavior, BattleCharacterModel character, CharacterClientModel client, SpineAdaptationViewDescription spineAdaptationViewDescription) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

