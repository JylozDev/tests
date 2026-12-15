namespace Game.Battle.EntityModel.VehicleBench;

public class GarageVehicleTargetProvider : TargetProvider
{
	private readonly int _entityId; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x30
	private readonly TargetAction _enterTargetAction; //Field offset: 0x38
	private readonly PartyModel _partyModel; //Field offset: 0x40
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x48
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x50
	private readonly LocalizedString _lockedVehicleString; //Field offset: 0x58
	private readonly INow _now; //Field offset: 0x60

	public GarageVehicleTargetProvider(int entityId, TargetAction action, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, LocalizationKeys localizationKeys, ISettlementHelperModel settlementHelperModel, PublicIdModel publicIdModel, LocalizedString lockedVehicleString, INow now) { }

	private bool CheckCooldown(BattleCharacterModel battleCharacter) { }

	protected virtual ITargetAction GetTargetAction() { }

	private bool IsCharacterAllowedToEnterVehicle() { }

	private bool IsOwnVehicle(long publicId) { }

	private bool IsPartyTeammateVehicle() { }

}

