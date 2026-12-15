namespace Game.Battle.EntityModel.Player;

public class TouchMemberPanelView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private HealthBarView <PlayerHpBar>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RegenerationBarView <RegenerationBarView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private SegmentedHealthBarView <PlayerArmorBar>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[EnumInfo(typeof(VoiceChatStatus))]
	[SerializeField]
	private EnumStateElement<VoiceChatStatus> <VoiceChatStateView>k__BackingField; //Field offset: 0x38

	public private SegmentedHealthBarView PlayerArmorBar
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HealthBarView PlayerHpBar
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RegenerationBarView RegenerationBarView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<VoiceChatStatus> VoiceChatStateView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TouchMemberPanelView() { }

	[CompilerGenerated]
	public SegmentedHealthBarView get_PlayerArmorBar() { }

	[CompilerGenerated]
	public HealthBarView get_PlayerHpBar() { }

	[CompilerGenerated]
	public RegenerationBarView get_RegenerationBarView() { }

	[CompilerGenerated]
	public EnumStateElement<VoiceChatStatus> get_VoiceChatStateView() { }

	[CompilerGenerated]
	private void set_PlayerArmorBar(SegmentedHealthBarView value) { }

	[CompilerGenerated]
	private void set_PlayerHpBar(HealthBarView value) { }

	[CompilerGenerated]
	private void set_RegenerationBarView(RegenerationBarView value) { }

	[CompilerGenerated]
	private void set_VoiceChatStateView(EnumStateElement<VoiceChatStatus> value) { }

}

