namespace Game.Battle;

public class ClanBattleTeamCacheUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<ClanBattleMemberModel> <>9__9_0; //Field offset: 0x8
		public static Predicate<ClanBattleMemberModel> <>9__9_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateTeam>b__9_0(ClanBattleMemberModel item) { }

		internal bool <UpdateTeam>b__9_1(ClanBattleMemberModel item) { }

	}

	private static readonly List<BattleCharacterSlotDescription> _removeList; //Field offset: 0x0
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x10
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x18
	private readonly ClientCharacterSlotsModel _characterSlotsModel; //Field offset: 0x20
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x28

	private static ClanBattleTeamCacheUpdater() { }

	public ClanBattleTeamCacheUpdater(ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, ClanBattleModel clanBattleModel, ClientCharacterSlotsModel characterSlotsModel, PublicIdModel publicIdModel, IRegisterDisposable registerDisposable) { }

	private bool TryFindPlayer(BattleCharacterSlotDescription battleCharacterSlotDescription, HashSet<ClanBattleMemberModel> memberModels, ClanBattleTeamDescription teamDescription) { }

	public override void Update() { }

	private void UpdateMyTeam() { }

	private static void UpdateTeam(ClanBattleTeamMembersModel membersModel, ClanBattleMembersModel teamModel) { }

}

