namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterCargoVisibleViewUpdater : LODUpdater
{
	private readonly CharacterCargoModel _cargoModel; //Field offset: 0x18
	private readonly GameObject _viewRight; //Field offset: 0x20
	private readonly GameObject _viewLeft; //Field offset: 0x28
	private readonly AnimationStateAssistant _assistant; //Field offset: 0x30
	private readonly CharacterClientModel _characterClient; //Field offset: 0x38
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x40
	private bool _isVisible; //Field offset: 0x48

	public CharacterCargoVisibleViewUpdater(CharacterCargoModel cargoModel, GameObject viewRight, GameObject viewLeft, CharacterAnimationView animationView, CharacterClientModel characterClient, IBattleCharacterStateModel stateModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool IsVisible() { }

}

