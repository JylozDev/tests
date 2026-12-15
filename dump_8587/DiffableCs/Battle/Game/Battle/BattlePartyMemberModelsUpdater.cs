namespace Game.Battle;

public class BattlePartyMemberModelsUpdater : IUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly BattlePartyMembersData _partyMembersData; //Field offset: 0x18
	private readonly PartyVehiclesData _partyVehiclesData; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x30
	private readonly PlayerBattleModel _playerBattleModel; //Field offset: 0x38

	public BattlePartyMemberModelsUpdater(PartyModel partyModel, BattlePartyMembersData partyMembersData, PartyVehiclesData partyVehiclesData, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private void ClearAllMembersInfo() { }

	public override void Update() { }

	private void UpdateCharacterPosition(PartyMemberModel partyMemberModel, int entityId) { }

	private void UpdateVehiclePosition(PartyMemberModel partyMemberModel) { }

}

