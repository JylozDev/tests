namespace UI;

public class ClickableButtonWithLoadingView : MonoBehaviour
{
	private enum ButtonState : int
	{
		Loading = 0,
		TimerAndText = 1,
		Text = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private HoldPointerButtonView <HoldPointer>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private GameObject _hotKeyParent; //Field offset: 0x30
	[SerializeField]
	private EnumStateElement<ButtonState> _buttonState; //Field offset: 0x38
	[SerializeField]
	private BaseDateView _timer; //Field offset: 0x40
	[SerializeField]
	private LocalizeStringEvent[] _texts; //Field offset: 0x48
	[SerializeField]
	private HighlightAnimationView _highlightAnimationView; //Field offset: 0x50

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HoldPointerButtonView HoldPointer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClickableButtonWithLoadingView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public HoldPointerButtonView get_HoldPointer() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_HoldPointer(HoldPointerButtonView value) { }

	public void SetHighlightedState(bool isHighlighted) { }

	public void SetHotKeyActive(bool isActive) { }

	public void SetInteractable(bool isActive, bool instantly = false) { }

	public void SetLoadingState() { }

	public void SetLocalize(LocalizedString localize) { }

	public void SetSimpleState() { }

	public void SetTimer(long time, TimeFormat format) { }

	public void SetTimer(long time) { }

	public void SetTimerState() { }

}

