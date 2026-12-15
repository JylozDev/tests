namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class CharacterHideWeaponByStateViewUpdater : IUpdater
{
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10
	private readonly EmotionModel _emotionModel; //Field offset: 0x18
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x20
	private readonly AnimationStateAssistant _animationStateAssistant; //Field offset: 0x28
	private readonly CharacterAnimationView _characterAnimationView; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public CharacterHideWeaponByStateViewUpdater(IBattleCharacterStateModel stateModel, EmotionModel emotionModel, SelectedWeaponModel selectedWeaponModel, AnimationStateAssistant animationStateAssistant) { }

	public override void Update() { }

}

