namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class CharacterSelectedThrowItemViewUpdater : LODUpdater
{
	private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
	private readonly EmotionModel _emotionModel; //Field offset: 0x28
	private readonly BattleCharacterEntityView _entityView; //Field offset: 0x30
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x38
	private readonly ThrowItemViewModel _throwItemViewModel; //Field offset: 0x40
	private readonly CompositeSharedMaterialsProvider _materialsProvider; //Field offset: 0x48
	private readonly AnimationStateAssistant _animationStateAssistant; //Field offset: 0x50
	private bool _isVisible; //Field offset: 0x58

	public CharacterSelectedThrowItemViewUpdater(ThrowableItemViewDescriptions throwableItemViewDescriptions, IBattleCharacterStateModel stateModel, EmotionModel emotionModel, SelectedItemModel selectedItem, BattleCharacterEntityView entityView, IRegisterDisposable characterDisposable, ThrowItemViewModel throwItemViewModel, CompositeSharedMaterialsProvider materialsProvider) { }

	private void Dispose() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

