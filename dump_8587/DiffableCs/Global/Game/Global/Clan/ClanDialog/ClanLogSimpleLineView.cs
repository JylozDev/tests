namespace Game.Global.Clan.ClanDialog;

public class ClanLogSimpleLineView : ClanLogLineView
{
	[SerializeField]
	private TextLabel<String, String, String> _title; //Field offset: 0x30

	public ClanLogSimpleLineView() { }

	public void SetTitle(string color, string mainText, string text) { }

}

