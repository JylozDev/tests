namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class HideItemByStateUpdater : IUpdater
{
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10
	private readonly EmotionModel _emotionModel; //Field offset: 0x18
	private readonly AnimationStateAssistant _animationStateAssistant; //Field offset: 0x20
	private readonly CharacterAnimationView _characterAnimationView; //Field offset: 0x28
	private readonly List<GameObject> _views; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public HideItemByStateUpdater(BattleCharacterModel characterModel, CharacterAnimationView characterAnimationView, List<GameObject> views) { }

	private bool IsVisible() { }

	public override void Update() { }

	private void UpdateViews() { }

}

