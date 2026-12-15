namespace Game.Global.ModalDialog.Button;

public class ButtonModel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public ButtonModel <>4__this; //Field offset: 0x10
		public Action action; //Field offset: 0x18

		public <>c__DisplayClass40_0() { }

		internal void <Set>b__0() { }

	}

	[CompilerGenerated]
	private LocalizedString <Text>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Action <OnButtonClick>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private InputAction <HintInputAction>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Func<Boolean> <Validator>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsLoadingCircleActive>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsModelActive>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <IsInteractable>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	private ConfirmationMode <ConfirmationMode>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private PrimaryButtonMode <PrimaryButtonMode>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsHover>k__BackingField; //Field offset: 0x3C

	public private ConfirmationMode ConfirmationMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private InputAction HintInputAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsHover
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private bool IsInteractable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsLoadingCircleActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsModelActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Action OnButtonClick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrimaryButtonMode PrimaryButtonMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Func<Boolean> Validator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ButtonModel() { }

	[CompilerGenerated]
	public ConfirmationMode get_ConfirmationMode() { }

	[CompilerGenerated]
	public InputAction get_HintInputAction() { }

	[CompilerGenerated]
	public bool get_IsHover() { }

	[CompilerGenerated]
	public bool get_IsInteractable() { }

	[CompilerGenerated]
	public bool get_IsLoadingCircleActive() { }

	[CompilerGenerated]
	public bool get_IsModelActive() { }

	[CompilerGenerated]
	public Action get_OnButtonClick() { }

	[CompilerGenerated]
	public PrimaryButtonMode get_PrimaryButtonMode() { }

	[CompilerGenerated]
	public LocalizedString get_Text() { }

	[CompilerGenerated]
	public Func<Boolean> get_Validator() { }

	public void Set(LocalizedString text, Action action, InputAction hintInputAction, Func<Boolean> validator, ConfirmationMode confirmationMode, PrimaryButtonMode primaryButtonMode = 0) { }

	[CompilerGenerated]
	private void set_ConfirmationMode(ConfirmationMode value) { }

	[CompilerGenerated]
	private void set_HintInputAction(InputAction value) { }

	[CompilerGenerated]
	public void set_IsHover(bool value) { }

	[CompilerGenerated]
	private void set_IsInteractable(bool value) { }

	[CompilerGenerated]
	private void set_IsLoadingCircleActive(bool value) { }

	[CompilerGenerated]
	private void set_IsModelActive(bool value) { }

	[CompilerGenerated]
	private void set_OnButtonClick(Action value) { }

	[CompilerGenerated]
	private void set_PrimaryButtonMode(PrimaryButtonMode value) { }

	[CompilerGenerated]
	private void set_Text(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Validator(Func<Boolean> value) { }

	public void SetInteractable(bool isInteractable) { }

	public void SetLoadingCircle(bool isLoadingCircleActive) { }

}

