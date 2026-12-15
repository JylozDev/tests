namespace Models.Models.WorldModel.VehiclesWorld;

public class VehiclesWorldModel
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x18
	private readonly SafeZoneWorldModel _safeZone; //Field offset: 0x20
	private readonly IParties _parties; //Field offset: 0x28
	private readonly ChangeSubscribeEntityModel _changeSubscribeEntityModel; //Field offset: 0x30
	private readonly BattleModeDescription _battleMode; //Field offset: 0x38
	private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel; //Field offset: 0x40
	private readonly OccupiedCharacterSlotsModel _occupiedCharacterSlotsModel; //Field offset: 0x48
	private readonly PartiesVehiclesModel _partiesVehiclesModel; //Field offset: 0x50
	private readonly VehicleMapTransformUpdateModel _vehicleMapTransformUpdateModel; //Field offset: 0x58
	private readonly BattlePartiesUnreleasedSlotsModel _partiesUnreleasedSlotsModel; //Field offset: 0x60
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x68
	private readonly OwnedVehiclesModel _ownedVehiclesModel; //Field offset: 0x70

	public VehiclesWorldModel(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, SafeZoneWorldModel safeZone, IParties parties, ChangeSubscribeEntityModel changeSubscribeEntityModel, BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel, PartiesVehiclesModel partiesVehiclesModel, VehicleMapTransformUpdateModel vehicleMapTransformUpdateModel, BattlePartiesUnreleasedSlotsModel partiesUnreleasedSlotsModel, IWorldInterruptModel worldInterruptModel) { }

	public void AddCharacterToVehicle(int characterEntityId, InVehicleModel characterInVehicle, CharacterControllerModel characterController, SubscribeEntitiesModel subscribeEntities, IEventModel characterWarpedEvent, int vehicleEntityId, VehicleSeatsModel vehicleSeats, VehicleSeatSlotDescription targetVehicleSeatSlot, VehicleTypeDescription vehicleType) { }

	public void AddCharacterToVehicle(BattleCharacterModel character, int vehicleEntityId, VehicleSeatsModel vehicleSeats, VehicleSeatSlotDescription targetVehicleSeatSlot, VehicleTypeDescription vehicleType) { }

	private void AddClanBattleTeamOwner(ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwnerModel, int characterId) { }

	public void AddVehicleCharacterOwnership(string characterPrivateId, long characterPublicId, VehicleModel vehicleModel) { }

	public void AddVehiclePartyAndClanBattleOwnership(BattleCharacterModel character, long vehicleOwnerPublicId, int vehicleEntityId, VehicleTypeDescription vehicleType, PartyVehicleOwnerModel vehiclePartyOwner, VehicleTransformModel vehicleTransform, ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwnerModel) { }

	private void AddVehiclePartyOwnership(long vehicleOwnerPublicId, int vehicleEntityId, VehicleTypeDescription vehicleType, PartyVehicleOwnerModel vehiclePartyOwner, VehicleTransformModel vehicleTransform, PartyModel partyModel) { }

	public void ChangeCharacterVehicleSeat(int characterEntityId, InVehicleModel characterInVehicle, IEventModel characterWarpedEvent, VehicleSeatsModel vehicleSeats, VehicleSeatSlotDescription newVehicleSeatSlot) { }

	public CarModel GetCarByCharacterInside(InVehicleModel characterInVehicle) { }

	public CarModel GetCarByEntityId(int entityId) { }

	public HelicopterModel GetHelicopterByCharacterInside(InVehicleModel characterInVehicle) { }

	public HelicopterModel GetHelicopterByEntityId(int entityId) { }

	public VehicleModel GetVehicleByCharacterInside(InVehicleModel characterInVehicle) { }

	public VehicleModel GetVehicleByEntityId(int entityId) { }

	public bool IsCharacterInsideCar(InVehicleModel characterInVehicle) { }

	public bool IsCharacterInsideHelicopter(InVehicleModel characterInVehicle) { }

	private void ObserveVehicleTrunkInventory(int characterEntityId, SubscribeEntitiesModel subscribeEntities, VehicleModel vehicle) { }

	public void RemoveAllCharactersFromVehicle(long now, VehicleSeatsModel vehicleSeats, int safeZoneFlags) { }

	public void RemoveCharacterFromVehicle(long now, ITransformModel characterTransform, CharacterReplicatedTransformModel replicatedTransformModel, LookDirectionModel lookDirectionModel, DesiredYawModel desiredYawModel, InVehicleModel characterInVehicle, IBattleCharacterStateModel stateModel, CharacterControllerModel characterController, VehicleLeaveModel characterVehicleLeave, IEventModel characterWarpedEvent, CharacterInterruptModel characterInterrupt, VehicleSeatsModel vehicleSeats, int safeZoneFlags) { }

	public void RemoveCharacterFromVehicle(long now, BattleCharacterModel character, VehicleSeatsModel vehicleSeats, int safeZoneFlags) { }

	public void RemoveCharactersFromVehicle(long now, VehicleSeatsModel vehicleSeats, int safeZoneFlags, int ignoreCharacterId) { }

	private void RemoveClanBattleTeamOwner(ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwnerModel) { }

	private void RemoveVehicleCharacterOwnership(VehicleModel vehicle) { }

	public void RemoveVehicleOwnership(VehicleModel vehicle) { }

	public void RemoveVehiclePartyOwnership(VehicleModel vehicle) { }

	public void SetVehicleDrownedState(long now, VehicleModel vehicle, bool value) { }

	public void SetVehicleEngineEnabled(int vehicleEntityId, long now) { }

	public void SyncVehiclePartyOwnership(long now, int vehicleOwnerEntityId, VehicleModel vehicle) { }

	public bool TryGetCarByCharacterInside(InVehicleModel characterInVehicle, out CarModel car) { }

	public bool TryGetCarByEntityId(int entityId, out CarModel car) { }

	public bool TryGetCharacterCar(int characterEntityId, out CarModel car) { }

	public bool TryGetCharacterHelicopter(int characterEntityId, out HelicopterModel helicopter) { }

	public bool TryGetCharacterVehicle(int characterEntityId, out VehicleModel vehicle) { }

	public bool TryGetHelicopterByCharacterInside(InVehicleModel characterInVehicle, out HelicopterModel helicopter) { }

	public bool TryGetHelicopterByEntityId(int entityId, out HelicopterModel helicopter) { }

	public bool TryGetVehicleByCharacterInside(InVehicleModel characterInVehicle, out VehicleModel vehicle) { }

	public bool TryGetVehicleByEntityId(int entityId, out VehicleModel vehicle) { }

	public bool TryGetVehicleByPublicId(long publicId, out VehicleModel vehicleModel) { }

}

