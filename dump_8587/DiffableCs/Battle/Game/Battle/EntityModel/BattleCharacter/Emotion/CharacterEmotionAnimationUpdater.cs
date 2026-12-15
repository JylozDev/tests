namespace Game.Battle.EntityModel.BattleCharacter.Emotion;

public class CharacterEmotionAnimationUpdater : IUpdater
{
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x10
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly AnimatorOverrideController _emotionOverrideController; //Field offset: 0x20
	private readonly AnimationStateAssistant _stateAssistant; //Field offset: 0x28
	private readonly EmotionModel _emotion; //Field offset: 0x30
	private readonly ICustomizationModel _customization; //Field offset: 0x38
	private readonly EmotionViewDescriptions _viewDescriptions; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly List<KeyValuePair`2<AnimationClip, AnimationClip>> _overrides; //Field offset: 0x50
	private int _togglingIndex; //Field offset: 0x58
	private bool _isActive; //Field offset: 0x5C
	private bool _isContentLoading; //Field offset: 0x5D
	private long _lastEndTs; //Field offset: 0x60
	private long _startTs; //Field offset: 0x68
	private long _lastFrameTs; //Field offset: 0x70

	public CharacterEmotionAnimationUpdater(ScopesLoadingModel scopesLoadingModel, CharacterAnimationView animationView, AnimatorOverrideController emotionOverrideController, EmotionModel emotion, ICustomizationModel customization, EmotionViewDescriptions viewDescriptions, INow now) { }

	private void GetClipsForOverride(int index, out AnimationClip precast, out AnimationClip cast) { }

	public override void Update() { }

}

