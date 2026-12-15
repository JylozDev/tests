namespace Game.Global.ModalDialog;

public class ModalDialogView : MonoBehaviour, IComponentContent
{
	internal enum PrimaryButtonMode : int
	{
		Primary = 0,
		RedWithTrashCan = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Close>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <ButtonPrimary>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <ButtonPrimaryRed>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<PrimaryButtonMode> <PrimaryButtonState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Animator <ButtonAnimatorPrimary>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ButtonPrimaryHintHolder>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private InputTextView <ButtonPrimaryHint>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <ButtonPrimaryCooldownText>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ButtonPrimaryContainer>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <ButtonSecondary>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ButtonSecondaryHintHolder>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private InputTextView <ButtonSecondaryHint>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <ToggleView>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Title>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private ModalCountdownView <ModalCountdownView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <Background>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <ContentContainer>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private RuntimeAnimatorController <ButtonAnimatorWithSimpleControllerPrimary>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private RuntimeAnimatorController <ButtonAnimatorWithHotkeyControllerPrimary>k__BackingField; //Field offset: 0xB0

	public private ClickButtonView Background
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Animator ButtonAnimatorPrimary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RuntimeAnimatorController ButtonAnimatorWithHotkeyControllerPrimary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RuntimeAnimatorController ButtonAnimatorWithSimpleControllerPrimary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private ButtonView ButtonPrimary
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject ButtonPrimaryContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> ButtonPrimaryCooldownText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InputTextView ButtonPrimaryHint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject ButtonPrimaryHintHolder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private ButtonView ButtonPrimaryRed
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ButtonView ButtonSecondary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InputTextView ButtonSecondaryHint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject ButtonSecondaryHintHolder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Close
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform ContentContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ModalCountdownView ModalCountdownView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<PrimaryButtonMode> PrimaryButtonState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent Title
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView ToggleView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public ModalDialogView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public ClickButtonView get_Background() { }

	[CompilerGenerated]
	public Animator get_ButtonAnimatorPrimary() { }

	[CompilerGenerated]
	public RuntimeAnimatorController get_ButtonAnimatorWithHotkeyControllerPrimary() { }

	[CompilerGenerated]
	public RuntimeAnimatorController get_ButtonAnimatorWithSimpleControllerPrimary() { }

	[CompilerGenerated]
	private ButtonView get_ButtonPrimary() { }

	[CompilerGenerated]
	public GameObject get_ButtonPrimaryContainer() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_ButtonPrimaryCooldownText() { }

	[CompilerGenerated]
	public InputTextView get_ButtonPrimaryHint() { }

	[CompilerGenerated]
	public GameObject get_ButtonPrimaryHintHolder() { }

	[CompilerGenerated]
	private ButtonView get_ButtonPrimaryRed() { }

	[CompilerGenerated]
	public ButtonView get_ButtonSecondary() { }

	[CompilerGenerated]
	public InputTextView get_ButtonSecondaryHint() { }

	[CompilerGenerated]
	public GameObject get_ButtonSecondaryHintHolder() { }

	[CompilerGenerated]
	public CompositeButtonView get_Close() { }

	[CompilerGenerated]
	public RectTransform get_ContentContainer() { }

	[CompilerGenerated]
	public ModalCountdownView get_ModalCountdownView() { }

	[CompilerGenerated]
	public EnumStateElement<PrimaryButtonMode> get_PrimaryButtonState() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Title() { }

	[CompilerGenerated]
	public ToggleStateView get_ToggleView() { }

	public ButtonView GetPrimaryButton() { }

	[CompilerGenerated]
	private void set_Background(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonAnimatorPrimary(Animator value) { }

	[CompilerGenerated]
	private void set_ButtonAnimatorWithHotkeyControllerPrimary(RuntimeAnimatorController value) { }

	[CompilerGenerated]
	private void set_ButtonAnimatorWithSimpleControllerPrimary(RuntimeAnimatorController value) { }

	[CompilerGenerated]
	private void set_ButtonPrimary(ButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonPrimaryContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_ButtonPrimaryCooldownText(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_ButtonPrimaryHint(InputTextView value) { }

	[CompilerGenerated]
	private void set_ButtonPrimaryHintHolder(GameObject value) { }

	[CompilerGenerated]
	private void set_ButtonPrimaryRed(ButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonSecondary(ButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonSecondaryHint(InputTextView value) { }

	[CompilerGenerated]
	private void set_ButtonSecondaryHintHolder(GameObject value) { }

	[CompilerGenerated]
	private void set_Close(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ContentContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_ModalCountdownView(ModalCountdownView value) { }

	[CompilerGenerated]
	private void set_PrimaryButtonState(EnumStateElement<PrimaryButtonMode> value) { }

	[CompilerGenerated]
	private void set_Title(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_ToggleView(ToggleStateView value) { }

}

