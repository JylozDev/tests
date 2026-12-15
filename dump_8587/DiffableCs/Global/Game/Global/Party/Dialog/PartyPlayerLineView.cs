namespace Game.Global.Party.Dialog;

public class PartyPlayerLineView : MonoBehaviour
{
	internal enum FrameState : int
	{
		Disabled = 0,
		Enabled = 1,
	}

	internal enum NicknameState : int
	{
		You = 0,
		InParty = 1,
		Invited = 2,
		Empty = 3,
	}

	internal enum PartyMemberCheckStatus : int
	{
		Context = 0,
		Waiting = 1,
		Ready = 2,
		Cancel = 3,
		Leave = 4,
		Empty = 5,
	}

	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, String> <Nickname>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GameObject <LeadMarker>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <LeaveButtonView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ContextButtonView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <ActiveStateGroup>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private StateGroup statusStateGroup; //Field offset: 0x48
	[SerializeField]
	private StateGroup frameStateGroup; //Field offset: 0x50
	[SerializeField]
	private GraphicsPalette colorDecor; //Field offset: 0x58
	[SerializeField]
	private GraphicsPalette colorIcon; //Field offset: 0x60
	[SerializeField]
	private GraphicsPalette namePalette; //Field offset: 0x68
	[SerializeField]
	private ColorPartyViewDescription colorPartyViewDescription; //Field offset: 0x70
	private int _index; //Field offset: 0x78

	public private StateGroup ActiveStateGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView ContextButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject LeadMarker
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView LeaveButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String, String> Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PartyPlayerLineView() { }

	[CompilerGenerated]
	public StateGroup get_ActiveStateGroup() { }

	[CompilerGenerated]
	public ClickButtonView get_ContextButtonView() { }

	[CompilerGenerated]
	public GameObject get_LeadMarker() { }

	[CompilerGenerated]
	public ClickButtonView get_LeaveButtonView() { }

	[CompilerGenerated]
	public TextLabel<String, String> get_Nickname() { }

	[CompilerGenerated]
	private void set_ActiveStateGroup(StateGroup value) { }

	[CompilerGenerated]
	private void set_ContextButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_LeadMarker(GameObject value) { }

	[CompilerGenerated]
	private void set_LeaveButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Nickname(TextLabel<String, String> value) { }

	public void SetColorIndex(int index) { }

	public void SetFrameState(FrameState state) { }

	public void SetNicknameState(NicknameState state) { }

	public void SetStatusState(PartyMemberCheckStatus state) { }

}

