namespace Game.Global.Clan.ClanDialog;

public class ClanParticipantLineView : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _nickname; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Int32> _reputationPoints; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _rankName; //Field offset: 0x30
	[SerializeField]
	private LocalizeStringEvent _rankIcon; //Field offset: 0x38
	[SerializeField]
	private StateElementBase _isPlayerState; //Field offset: 0x40
	[SerializeField]
	private StateElementBase _selection; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private OnlineStatusView <OnlineStatus>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <ContextMenuContainer>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Menu>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Leave>k__BackingField; //Field offset: 0x68
	private string _oldNickname; //Field offset: 0x70

	public private RectTransform ContextMenuContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Leave
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Menu
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private OnlineStatusView OnlineStatus
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanParticipantLineView() { }

	[CompilerGenerated]
	public RectTransform get_ContextMenuContainer() { }

	[CompilerGenerated]
	public CompositeButtonView get_Leave() { }

	[CompilerGenerated]
	public CompositeButtonView get_Menu() { }

	[CompilerGenerated]
	public OnlineStatusView get_OnlineStatus() { }

	[CompilerGenerated]
	private void set_ContextMenuContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_Leave(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Menu(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_OnlineStatus(OnlineStatusView value) { }

	public void SetIsPlayer(bool isPlayer) { }

	public void SetNickname(string nickname) { }

	public void SetRank(LocalizedString rankName, LocalizedString rankIcon) { }

	public void SetReputationPoints(int points) { }

	public void SetSelect(bool selected) { }

}

