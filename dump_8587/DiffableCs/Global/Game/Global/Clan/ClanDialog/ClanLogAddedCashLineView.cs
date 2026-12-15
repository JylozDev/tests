namespace Game.Global.Clan.ClanDialog;

public class ClanLogAddedCashLineView : ClanLogLineView
{
	[SerializeField]
	private TextLabel<String, Money, String> _moneyTitle; //Field offset: 0x30

	public ClanLogAddedCashLineView() { }

	public void SetTitle(string color, Money money, string text) { }

}

