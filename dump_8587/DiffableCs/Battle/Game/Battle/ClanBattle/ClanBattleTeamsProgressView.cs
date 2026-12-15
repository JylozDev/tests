namespace Game.Battle.ClanBattle;

public class ClanBattleTeamsProgressView : MonoBehaviour
{
	[SerializeField]
	private BarView _myTeamBar; //Field offset: 0x20
	[SerializeField]
	private BarView _enemyTeamBar; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _myTeamCount; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _enemyTeamCount; //Field offset: 0x38
	[SerializeField]
	private LocalizedString _undefinedMembersCount; //Field offset: 0x40
	private int _myTeamCap; //Field offset: 0x48
	private int _enemyTeamCap; //Field offset: 0x4C
	private int _myCount; //Field offset: 0x50
	private Nullable<Int32> _enemyCount; //Field offset: 0x54

	public ClanBattleTeamsProgressView() { }

	public void SetEnemyTeam(Nullable<Int32> count) { }

	public void SetMax(int myTeamCap, int enemyTeamCap) { }

	public void SetMyTeam(int count) { }

}

