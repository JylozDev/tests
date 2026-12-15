namespace Game.Battle.EntityModel.CashWithdrawal;

[CreateAssetMenu(fileName = "CashWithdrawalViewDescription", menuName = "ScriptableObjects/ViewDescription/CashWithdrawalViewDescription")]
public class CashWithdrawalViewDescriptions : ScriptableObject
{
	[CompilerGenerated]
	[Header("Снятие наличных в Банкомате")]
	[SerializeField]
	private Event <AtmConfirm>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Header("Снятие наличных у НПС")]
	[SerializeField]
	private Event <BankerConfirm>k__BackingField; //Field offset: 0x20

	public private Event AtmConfirm
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event BankerConfirm
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CashWithdrawalViewDescriptions() { }

	[CompilerGenerated]
	public Event get_AtmConfirm() { }

	[CompilerGenerated]
	public Event get_BankerConfirm() { }

	[CompilerGenerated]
	private void set_AtmConfirm(Event value) { }

	[CompilerGenerated]
	private void set_BankerConfirm(Event value) { }

}

