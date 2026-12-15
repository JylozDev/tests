namespace Game.Battle.EntityModel.BattleCharacter.Emotion;

public class CharacterEmotionSoundUpdater : LODUpdater
{
	private readonly EmotionModel _emotion; //Field offset: 0x18
	private readonly EmotionViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private EmotionDescription _emotionDescription; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x38
	private long _endTs; //Field offset: 0x40

	public CharacterEmotionSoundUpdater(EmotionModel emotion, EmotionViewDescriptions viewDescriptions, GameObject soundEmitter, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void Stop() { }

}

