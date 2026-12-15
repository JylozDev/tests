namespace Game.Battle.ClanBattle;

public class ClanBattleMemberView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Kick>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _nickname; //Field offset: 0x28
	[EnumInfo(typeof(ClanCharacterStatus))]
	[SerializeField]
	private EnumStateElement<ClanCharacterStatus> _characterStatus; //Field offset: 0x30
	[EnumInfo(typeof(ClanNicknameStatus))]
	[SerializeField]
	private EnumStateElement<ClanNicknameStatus> _nicknameColor; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI _rankPictogram; //Field offset: 0x40
	private string _oldPictogram; //Field offset: 0x48
	private string _oldNickname; //Field offset: 0x50
	private LocalizedString _oldRankIcon; //Field offset: 0x58

	public private CompositeButtonView Kick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanBattleMemberView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Kick() { }

	[CompilerGenerated]
	private void set_Kick(CompositeButtonView value) { }

	public void SetNickname(string rankPictogram, string nickname) { }

	public void SetNicknameStatus(ClanNicknameStatus status) { }

	public void SetStatus(ClanCharacterStatus statusIndex) { }

}

