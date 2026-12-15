namespace Game.Battle.ClanBattle;

public class ClanBattleTeamView : MonoBehaviour
{
	[SerializeField]
	private ClanEmblemView _emblem; //Field offset: 0x20
	[SerializeField]
	private TextLabel<String, String> _clanName; //Field offset: 0x28
	[SerializeField]
	private StateElementBase _teamStatus; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _memberCount; //Field offset: 0x38
	[SerializeField]
	private GameObject _emptyListPanel; //Field offset: 0x40
	[SerializeField]
	private GameObject _undefinedListPanel; //Field offset: 0x48
	[SerializeField]
	private LocalizedString _undefinedMembersCount; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Transform <MembersContainer>k__BackingField; //Field offset: 0x58
	private Nullable<Int32> _oldCount; //Field offset: 0x60
	private int _oldCapacity; //Field offset: 0x68

	public private Transform MembersContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanBattleTeamView() { }

	[CompilerGenerated]
	public Transform get_MembersContainer() { }

	[CompilerGenerated]
	private void set_MembersContainer(Transform value) { }

	public void SetClanInfo(string clanName, string clanTag, Sprite emblemSprite, bool isTeamAttacker) { }

	public void SetMemberCount(Nullable<Int32> count, int maxCapacity) { }

	public void ShowEmptyList(bool value) { }

	public void ShowUndefinedList() { }

}

