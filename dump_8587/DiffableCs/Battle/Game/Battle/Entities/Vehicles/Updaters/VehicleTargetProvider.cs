namespace Game.Battle.Entities.Vehicles.Updaters;

public class VehicleTargetProvider : TargetProvider
{
	private readonly VehicleModel _vehicleServerModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly TargetAction _enterTargetAction; //Field offset: 0x30
	private readonly UnityRaycastTargetOptions _options; //Field offset: 0x38
	private readonly PartyModel _partyModel; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x48
	private readonly ITargetAction _enterPoliceVehicleUnavailable; //Field offset: 0x50
	private readonly BattleModeDescription _battleModeDescription; //Field offset: 0x58
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x60
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x68
	private readonly UnavailableTargetAction _unavailableInteractionAction; //Field offset: 0x70
	private bool _isHintInvisible; //Field offset: 0x78

	public VehicleTargetProvider(VehicleModel vehicleServerModel, IBattleEntitiesModel battleEntitiesModel, TargetAction enterTargetAction, PartyModel partyModel, UnavailableTargetActionsKeys unavailableKeys, ITargetAction enterPoliceVehicleUnavailable, BattleModeDescription battleModeDescription, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, VehicleOwnersModel vehicleOwnersModel, UnavailableTargetAction unavailableInteractionAction) { }

	protected virtual ITargetAction GetTargetAction() { }

	private bool HasAvailableSlotToEnter(PlayerEntityModel player) { }

	private bool IsCharacterAllowedToEnterVehicle(PlayerEntityModel player) { }

	private bool IsClanBattleTeammate(ClanBattleVehicleTeamOwnerModel clanBattleTeamOwner) { }

	private bool IsOwnVehicle(PlayerEntityModel player) { }

	private bool IsPartyTeammateVehicle() { }

	private bool IsPlayerInsideVehicle(PlayerEntityModel player) { }

}

