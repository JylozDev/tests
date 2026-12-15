namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingDialogView : MonoBehaviour
{
	internal enum BankAccountState : int
	{
		Absent = 0,
		Open = 1,
	}

	internal enum TabsState : int
	{
		Deposit = 0,
		Laundering = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private InventoryDialogHeaderView <Header>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private MoneyLaunderingDepositView <Deposit>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private MoneyLaunderingConversionView <Conversion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private MoneyLaunderingOutcomeView <Outcome>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private MoneyView <CleanCashMoneyView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ChosenCompositeButtonView <DepositTabButton>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ChosenCompositeButtonView <LaunderingTabButton>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <TabStateSwitcher>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <BankAccountSwitcher>k__BackingField; //Field offset: 0x60

	public private StateGroup BankAccountSwitcher
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MoneyView CleanCashMoneyView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MoneyLaunderingConversionView Conversion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MoneyLaunderingDepositView Deposit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ChosenCompositeButtonView DepositTabButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryDialogHeaderView Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ChosenCompositeButtonView LaunderingTabButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MoneyLaunderingOutcomeView Outcome
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateGroup TabStateSwitcher
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MoneyLaunderingDialogView() { }

	[CompilerGenerated]
	public StateGroup get_BankAccountSwitcher() { }

	[CompilerGenerated]
	public MoneyView get_CleanCashMoneyView() { }

	[CompilerGenerated]
	public MoneyLaunderingConversionView get_Conversion() { }

	[CompilerGenerated]
	public MoneyLaunderingDepositView get_Deposit() { }

	[CompilerGenerated]
	public ChosenCompositeButtonView get_DepositTabButton() { }

	[CompilerGenerated]
	public InventoryDialogHeaderView get_Header() { }

	[CompilerGenerated]
	public ChosenCompositeButtonView get_LaunderingTabButton() { }

	[CompilerGenerated]
	public MoneyLaunderingOutcomeView get_Outcome() { }

	[CompilerGenerated]
	public StateGroup get_TabStateSwitcher() { }

	[CompilerGenerated]
	private void set_BankAccountSwitcher(StateGroup value) { }

	[CompilerGenerated]
	private void set_CleanCashMoneyView(MoneyView value) { }

	[CompilerGenerated]
	private void set_Conversion(MoneyLaunderingConversionView value) { }

	[CompilerGenerated]
	private void set_Deposit(MoneyLaunderingDepositView value) { }

	[CompilerGenerated]
	private void set_DepositTabButton(ChosenCompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Header(InventoryDialogHeaderView value) { }

	[CompilerGenerated]
	private void set_LaunderingTabButton(ChosenCompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Outcome(MoneyLaunderingOutcomeView value) { }

	[CompilerGenerated]
	private void set_TabStateSwitcher(StateGroup value) { }

}

