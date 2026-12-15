namespace Game.Global.Clan;

public class ClanFinancesView : MonoBehaviour
{
	internal enum BankAccountState : int
	{
		Open = 0,
		Absent = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <Finances>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <TransferFinances>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <BankAccountStateGroup>k__BackingField; //Field offset: 0x30

	public private StateGroup BankAccountStateGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money> Finances
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView TransferFinances
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanFinancesView() { }

	[CompilerGenerated]
	public StateGroup get_BankAccountStateGroup() { }

	[CompilerGenerated]
	public TextLabel<Money> get_Finances() { }

	[CompilerGenerated]
	public CompositeButtonView get_TransferFinances() { }

	[CompilerGenerated]
	private void set_BankAccountStateGroup(StateGroup value) { }

	[CompilerGenerated]
	private void set_Finances(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_TransferFinances(CompositeButtonView value) { }

}

