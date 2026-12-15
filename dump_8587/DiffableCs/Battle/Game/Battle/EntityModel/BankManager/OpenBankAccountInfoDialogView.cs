namespace Game.Battle.EntityModel.BankManager;

public class OpenBankAccountInfoDialogView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<String> _openPrice; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <OpenButton>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CancelButton>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ExitBackgroundButton>k__BackingField; //Field offset: 0x38

	public private CompositeButtonView CancelButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView ExitBackgroundButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView OpenButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public OpenBankAccountInfoDialogView() { }

	[CompilerGenerated]
	public CompositeButtonView get_CancelButton() { }

	[CompilerGenerated]
	public ClickButtonView get_ExitBackgroundButton() { }

	[CompilerGenerated]
	public CompositeButtonView get_OpenButton() { }

	[CompilerGenerated]
	private void set_CancelButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ExitBackgroundButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_OpenButton(CompositeButtonView value) { }

	public void SetPrice(Money money) { }

}

