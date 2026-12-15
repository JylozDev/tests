namespace Game.Global.Clan.ClanDialog;

public class ClanRequestLineView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TimeStatusView <TimeStatus>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Accept>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Decline>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _nickname; //Field offset: 0x38
	[SerializeField]
	private TextLabel<Int32> _reputationPoints; //Field offset: 0x40

	public private CompositeButtonView Accept
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Decline
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TimeStatusView TimeStatus
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanRequestLineView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Accept() { }

	[CompilerGenerated]
	public CompositeButtonView get_Decline() { }

	[CompilerGenerated]
	public TimeStatusView get_TimeStatus() { }

	[CompilerGenerated]
	private void set_Accept(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Decline(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_TimeStatus(TimeStatusView value) { }

	public void SetDescription(string nickname, int points) { }

}

