namespace Game.Battle.ClanBattle;

public class ClanBattleTeamViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<IDisposableContent`1<ClanBattleMemberView>> <>9__13_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__13_1(IDisposableContent<ClanBattleMemberView> item) { }

	}

	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClickableItemsModel<BattleCharacterSlotDescription> _kickOutItems; //Field offset: 0x18
	private readonly int _teamCapacity; //Field offset: 0x20
	private readonly ClanBattleTeamMembersModel _teamMembersModel; //Field offset: 0x28
	private readonly PooledLoadedComponentContent<ClanBattleMemberView> _memberTemplate; //Field offset: 0x30
	private readonly ClanBattleMemberSlotDescription _playerSlot; //Field offset: 0x38
	private readonly ClanRankViewDescriptions _clanRankViewDescriptions; //Field offset: 0x40
	private readonly ClanBattleTeamModel _clanBattleTeamModel; //Field offset: 0x48
	private readonly ClanBattleTeamView _view; //Field offset: 0x50
	private readonly ClanBattlePhaseModel _phase; //Field offset: 0x58
	private readonly Transform _parent; //Field offset: 0x60
	private readonly List<IDisposableContent`1<ClanBattleMemberView>> _memberViews; //Field offset: 0x68
	private readonly bool _isMyTeam; //Field offset: 0x70

	public ClanBattleTeamViewUpdater(ClanModel clanModel, bool isTeamAttacker, ClickableItemsModel<BattleCharacterSlotDescription> kickOutItems, int teamCapacity, ClanBattleTeamModel clanBattleTeamModel, ClanBattleTeamView view, ClanBattlePhaseModel phase, ClanEmblemViewDescriptions clanEmblemViewDescriptions, ClanBattleTeamMembersModel teamMembersModel, PooledLoadedComponentContent<ClanBattleMemberView> memberTemplate, IRegisterDisposable registerDisposable, ClanBattleMemberSlotDescription playerSlot, ClanRankViewDescriptions clanRankViewDescriptions) { }

	[CompilerGenerated]
	private void <.ctor>b__13_0() { }

	private ClanCharacterStatus GetLeftStatus(ClanBattleMemberModel memberModel) { }

	private ClanNicknameStatus GetNicknameStatus(ClanBattleMemberModel memberModel) { }

	private void SetMemberModelsToViews(int startIndex, HashSet<ClanBattleMemberModel> memberModels, out int finishIndex) { }

	private void SetMemberModelToView(ClanBattleMemberView view, ClanBattleMemberModel memberModel) { }

	public override void Update() { }

	private void UpdateMemberCount(bool isUndefined) { }

	private void UpdateMemberViews(bool isUndefined) { }

}

