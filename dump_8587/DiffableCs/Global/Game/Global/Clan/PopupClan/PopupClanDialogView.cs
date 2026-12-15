namespace Game.Global.Clan.PopupClan;

public class PopupClanDialogView : MonoBehaviour
{
	internal struct Condition
	{
		public ConditionType Type; //Field offset: 0x0
		public EnumStateElement<ConditionState> State; //Field offset: 0x8

	}

	internal enum ConditionState : int
	{
		NotCompleted = 0,
		Completed = 1,
	}

	internal enum ConditionType : int
	{
		None = 0,
		BankAccount = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private ClickableButtonWithLoadingView <CreateButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickableButtonWithLoadingView <JoinButton>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Close>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CloseBg>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Condition[] <Conditions>k__BackingField; //Field offset: 0x40

	public private CompositeButtonView Close
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView CloseBg
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Condition[] Conditions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickableButtonWithLoadingView CreateButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickableButtonWithLoadingView JoinButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PopupClanDialogView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Close() { }

	[CompilerGenerated]
	public CompositeButtonView get_CloseBg() { }

	[CompilerGenerated]
	public Condition[] get_Conditions() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView get_CreateButton() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView get_JoinButton() { }

	[CompilerGenerated]
	private void set_Close(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_CloseBg(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Conditions(Condition[] value) { }

	[CompilerGenerated]
	private void set_CreateButton(ClickableButtonWithLoadingView value) { }

	[CompilerGenerated]
	private void set_JoinButton(ClickableButtonWithLoadingView value) { }

}

