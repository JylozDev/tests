namespace Game.Global.Clan.ClanSearch;

public class ClanSearchLineView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClanEmblemView <Emblem>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Select>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private StateGroup _selectionState; //Field offset: 0x30
	[SerializeField]
	private StateGroup _requestState; //Field offset: 0x38
	[SerializeField]
	private StateGroup _pointState; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, String> <ClanName>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private TextMeshProUGUI _participantsCount; //Field offset: 0x50
	[SerializeField]
	private TextLabel<Int32> _reputationPoints; //Field offset: 0x58
	[SerializeField]
	private LocalizeStringEvent _status; //Field offset: 0x60
	[SerializeField]
	private TextMeshProUGUI _statusText; //Field offset: 0x68
	[SerializeField]
	private LocalizeStringEvent _language; //Field offset: 0x70

	public private TextLabel<String, String> ClanName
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

	public private CompositeButtonView Select
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanSearchLineView() { }

	[CompilerGenerated]
	public TextLabel<String, String> get_ClanName() { }

	[CompilerGenerated]
	public ClanEmblemView get_Emblem() { }

	[CompilerGenerated]
	public CompositeButtonView get_Select() { }

	[CompilerGenerated]
	private void set_ClanName(TextLabel<String, String> value) { }

	[CompilerGenerated]
	private void set_Emblem(ClanEmblemView value) { }

	[CompilerGenerated]
	private void set_Select(CompositeButtonView value) { }

	public void SetLanguage(LocalizedString language) { }

	public void SetParticipantsCount(int count, int max) { }

	public void SetPoints(int value) { }

	public void SetRequestSent(bool selected) { }

	public void SetSelected(bool selected) { }

	public void SetStatus(LocalizedString status, Color color, bool isRequestSent) { }

}

