namespace Game.Global.Party;

public class PartyMemberPanelView : MonoBehaviour
{
	internal enum PartyMemberCheckStatus : int
	{
		None = 0,
		Waiting = 1,
		Ready = 2,
		Cancel = 3,
	}

	private enum PartyMemberLeader : int
	{
		NotLeader = 0,
		Leader = 1,
	}

	internal enum PartyViewType : int
	{
		Default = 0,
		OtherLayer = 1,
		Status = 2,
		Death = 3,
	}

	internal enum ProgressState : int
	{
		Negative = 0,
		Normal = 1,
	}

	[SerializeField]
	public HealthBarView HealthBarView; //Field offset: 0x20
	[SerializeField]
	public SegmentedHealthBarView ArmorBarView; //Field offset: 0x28
	[SerializeField]
	private GameObject _progressTimerHolder; //Field offset: 0x30
	[EnumInfo(typeof(ProgressState))]
	[SerializeField]
	private EnumStateElement<ProgressState> _progressTimerState; //Field offset: 0x38
	[SerializeField]
	public PartyArrestedTimerView ArrestedTimerView; //Field offset: 0x40
	[SerializeField]
	public PercentBuffView BuffView; //Field offset: 0x48
	[EnumInfo(typeof(PartyMemberLeader))]
	[SerializeField]
	private EnumStateElement<PartyMemberLeader> _leaderState; //Field offset: 0x50
	[EnumInfo(typeof(PartyMemberCheckStatus))]
	[SerializeField]
	private EnumStateElement<PartyMemberCheckStatus> _statusState; //Field offset: 0x58
	[EnumInfo(typeof(PartyViewType))]
	[SerializeField]
	private EnumStateElement<PartyViewType> _partyViewState; //Field offset: 0x60
	[SerializeField]
	private GraphicsPalette[] _colorImages; //Field offset: 0x68
	[SerializeField]
	private ColorPartyViewDescription _colorPartyViewDescription; //Field offset: 0x70
	[SerializeField]
	private LocalizeStringEvent _locationName; //Field offset: 0x78
	[SerializeField]
	private TextMeshProUGUI _nicknameTmp; //Field offset: 0x80
	private bool _isOnline; //Field offset: 0x88
	private bool _isSameLayer; //Field offset: 0x89
	private int _oldColor; //Field offset: 0x8C
	private bool _isRealm; //Field offset: 0x90

	public PartyMemberPanelView() { }

	public void SetColor(int index) { }

	public void SetLeader(bool isLeader) { }

	public void SetLocationName(IText locationName) { }

	public void SetNickname(string nickname) { }

	public void SetProgressSettings(bool isVisible, bool isShowProgressTime, ProgressState progressState) { }

	public void SetStatus(PartyMemberCheckStatus status) { }

	public void SetViewState(PartyViewType state) { }

}

