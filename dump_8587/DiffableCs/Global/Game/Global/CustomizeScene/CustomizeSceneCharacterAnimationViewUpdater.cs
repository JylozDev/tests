namespace Game.Global.CustomizeScene;

public class CustomizeSceneCharacterAnimationViewUpdater : IUpdater
{
	private readonly CustomizeCharacterAnimationView _animator; //Field offset: 0x10
	private readonly AnimationModel _animationModel; //Field offset: 0x18
	private readonly CharacterTemporaryModel _characterModel; //Field offset: 0x20
	private readonly ISexModel _sexModel; //Field offset: 0x28
	private readonly SkinLoadingModel<String> _emotionLoadingModel; //Field offset: 0x30
	private readonly EmotionViewDescriptions _emotionViewDescriptions; //Field offset: 0x38
	private readonly CharacterSexDescription _sexDescription; //Field offset: 0x40
	private readonly GameObject _soundEmitter; //Field offset: 0x48
	private readonly AnimatorOverrideController _overrideController; //Field offset: 0x50
	private readonly List<KeyValuePair`2<AnimationClip, AnimationClip>> _overrides; //Field offset: 0x58
	private int _hash; //Field offset: 0x60
	private float _cooldown; //Field offset: 0x64
	private float _emotionEndTime; //Field offset: 0x68
	private EmotionDescription _emotionDescription; //Field offset: 0x70
	private bool _wasAnimateOnNavigationTab; //Field offset: 0x78
	private int _togglingIndex; //Field offset: 0x7C
	private bool _isSexChanged; //Field offset: 0x80
	private AnimationType _previousAnimationType; //Field offset: 0x84

	public CustomizeSceneCharacterAnimationViewUpdater(CustomizeCharacterAnimationView animator, AnimationModel animationModel, CharacterTemporaryModel characterModel, ISexModel sexModel, SkinLoadingModel<String> emotionLoadingModel, EmotionViewDescriptions emotionViewDescriptions, CharacterSexDescription sexDescription, GameObject soundEmitter, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__18_0() { }

	private void GetClipsForOverride(int index, out AnimationClip precast, out AnimationClip cast) { }

	private void ResetCharacter() { }

	private void StopEmotionSound() { }

	public override void Update() { }

	private void UpdateByCharacter(Int32[] animations) { }

	private void UpdateByEmotion() { }

	private void UpdateByMainTab() { }

}

