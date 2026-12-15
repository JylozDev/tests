namespace Game.Battle.ClanBattle;

public class ClanMembersMapMarkerUpdater : IUpdater
{
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x10
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly ClientCharacterSlotsModel _characterSlotsModel; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"MapModel", "PositionModel"})]
	private readonly Dictionary<ClanBattleMemberModel, ValueTuple`2<MovableMapMarkerModel, LerpPositionModel>> _models; //Field offset: 0x30
	private readonly HashSet<ClanBattleMemberModel> _modelsToRemove; //Field offset: 0x38
	private ClanBattleTeamDescription _team; //Field offset: 0x40

	public ClanMembersMapMarkerUpdater(ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, IRegisterDisposable registerDisposable, MapMarkersModel mapMarkersModel, PartyModel partyModel, ClientCharacterSlotsModel characterSlotsModel) { }

	private void Dispose() { }

	private bool IsShow(ClanBattleMemberModel model) { }

	public override void Update() { }

}

