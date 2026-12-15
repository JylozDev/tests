namespace Game.Global.Clan;

public class ClanCardInfoView : MonoBehaviour
{
	[SerializeField]
	public ClanEmblemView Emblem; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, String> <ClanName>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _leaderNickname; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <ReputationPoints>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <MembersCount>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <ConquestObjectsCount>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <ConquestSectorsCount>k__BackingField; //Field offset: 0x50

	public private TextLabel<String, String> ClanName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> ConquestObjectsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> ConquestSectorsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> MembersCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> ReputationPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanCardInfoView() { }

	[CompilerGenerated]
	public TextLabel<String, String> get_ClanName() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_ConquestObjectsCount() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_ConquestSectorsCount() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_MembersCount() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_ReputationPoints() { }

	[CompilerGenerated]
	private void set_ClanName(TextLabel<String, String> value) { }

	[CompilerGenerated]
	private void set_ConquestObjectsCount(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_ConquestSectorsCount(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_MembersCount(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_ReputationPoints(TextLabel<Int32> value) { }

	public void SetLeader(string leaderNickname) { }

}

