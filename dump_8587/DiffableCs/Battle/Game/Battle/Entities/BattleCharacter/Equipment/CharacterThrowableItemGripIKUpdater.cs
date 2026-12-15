namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class CharacterThrowableItemGripIKUpdater : LODUpdater
{
	private readonly ThrowableItemViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x20
	private readonly PoseIKView _rightWristPose; //Field offset: 0x28
	private readonly CharacterSexModel _sex; //Field offset: 0x30
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x38
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x40
	private ThrowableItemDescription _oldItem; //Field offset: 0x48
	private readonly PoseIKView _leftWristPost; //Field offset: 0x50

	public CharacterThrowableItemGripIKUpdater(ThrowableItemViewDescriptions viewDescriptions, SelectedItemModel selectedItem, CharacterWithWeaponAnimationView animationView, CharacterSexModel sex, IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel) { }

	private ThrowableItemDescription GetCurrentItem() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

