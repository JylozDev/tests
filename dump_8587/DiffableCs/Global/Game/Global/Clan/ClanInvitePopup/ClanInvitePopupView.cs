namespace Game.Global.Clan.ClanInvitePopup;

public class ClanInvitePopupView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <AcceptButtonView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <DeclineButtonView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, String> <ClanName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ClanEmblemView <Emblem>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private TextLabel<String> _description; //Field offset: 0x40
	[SerializeField]
	private TextLabel<Int32> _reputationPoints; //Field offset: 0x48
	[SerializeField]
	private SlicedFilledImage _progressRect; //Field offset: 0x50
	private string _nickname; //Field offset: 0x58
	private int _points; //Field offset: 0x60

	public private ClickButtonView AcceptButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String, String> ClanName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView DeclineButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanEmblemView Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanInvitePopupView() { }

	[CompilerGenerated]
	public ClickButtonView get_AcceptButtonView() { }

	[CompilerGenerated]
	public TextLabel<String, String> get_ClanName() { }

	[CompilerGenerated]
	public ClickButtonView get_DeclineButtonView() { }

	[CompilerGenerated]
	public ClanEmblemView get_Emblem() { }

	[CompilerGenerated]
	private void set_AcceptButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_ClanName(TextLabel<String, String> value) { }

	[CompilerGenerated]
	private void set_DeclineButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Emblem(ClanEmblemView value) { }

	public void SetNickname(string nickname) { }

	public void SetProgress(float val) { }

	public void SetReputationPoints(int points) { }

}

