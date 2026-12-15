namespace Game.Global.UI;

public class PercentBuffView : MonoBehaviour, IComponentContent
{
	internal enum BackgroundState : int
	{
		Negative = 0,
		Normal = 1,
	}

	internal enum ModifierState : int
	{
		Percent = 0,
		Level = 1,
		Solo = 2,
		Duo = 3,
	}

	internal enum ProgressState : int
	{
		Negative = 0,
		Normal = 1,
		Positive = 2,
	}

	[SerializeField]
	private Image _icon; //Field offset: 0x20
	[SerializeField]
	private EnumStateElement<BackgroundState> _iconState; //Field offset: 0x28
	[SerializeField]
	private EnumStateElement<BackgroundState> _backgroundState; //Field offset: 0x30
	[SerializeField]
	private GameObject _modifierHolder; //Field offset: 0x38
	[SerializeField]
	private StateElementBase _modifierState; //Field offset: 0x40
	[SerializeField]
	private TextLabel<Single> _modifier; //Field offset: 0x48
	[SerializeField]
	private GameObject _stackHolder; //Field offset: 0x50
	[SerializeField]
	private TextLabel<Int32> _stack; //Field offset: 0x58
	[SerializeField]
	private GameObject _progressHolder; //Field offset: 0x60
	[SerializeField]
	private EnumStateElement<ProgressState> _progressState; //Field offset: 0x68
	[SerializeField]
	private Image _progress; //Field offset: 0x70
	[SerializeField]
	private ColorTweenAnimation _animNegative; //Field offset: 0x78
	[SerializeField]
	private ColorTweenAnimation _animNormal; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private TweenAnimation <LevelUpAnimation>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private TweenAnimation <AppearanceAnimation>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private TweenAnimation <Animation>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0xA0

	public private TweenAnimation Animation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TweenAnimation AppearanceAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TweenAnimation LevelUpAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public PercentBuffView() { }

	[CompilerGenerated]
	public TweenAnimation get_Animation() { }

	[CompilerGenerated]
	public TweenAnimation get_AppearanceAnimation() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public TweenAnimation get_LevelUpAnimation() { }

	public void PlayAnimatingStack(ProgressState state) { }

	public void Reset() { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_Animation(TweenAnimation value) { }

	[CompilerGenerated]
	private void set_AppearanceAnimation(TweenAnimation value) { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_LevelUpAnimation(TweenAnimation value) { }

	public void SetActiveModifier(bool isVisible) { }

	public void SetActiveStack(bool isVisible) { }

	public void SetBackground(BackgroundState backgroundState) { }

	public void SetIcon(Sprite sprite) { }

	public void SetModifier(float amount, ModifierState modifierState) { }

	public void SetProgress(float progress) { }

	public void SetProgressSettings(bool isVisible, ProgressState progressState) { }

	public void SetStack(int value) { }

}

