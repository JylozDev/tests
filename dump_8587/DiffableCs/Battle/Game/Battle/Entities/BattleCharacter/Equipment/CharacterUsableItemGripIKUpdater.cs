namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class CharacterUsableItemGripIKUpdater : LODUpdater
{
	private readonly UsableItemViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x20
	private readonly PoseIKView _rightWristPose; //Field offset: 0x28
	private readonly PoseIKView _leftWristPost; //Field offset: 0x30
	private readonly CharacterSexModel _sex; //Field offset: 0x38
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x40
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x48
	private UsableItemDescription _oldItem; //Field offset: 0x50
	private bool _isEnable; //Field offset: 0x58
	private bool _isAvailable; //Field offset: 0x59

	public CharacterUsableItemGripIKUpdater(UsableItemViewDescriptions viewDescriptions, SelectedItemModel selectedItem, CharacterWithWeaponAnimationView animationView, CharacterSexModel sex, IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel) { }

	private UsableItemDescription GetCurrentItem() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

