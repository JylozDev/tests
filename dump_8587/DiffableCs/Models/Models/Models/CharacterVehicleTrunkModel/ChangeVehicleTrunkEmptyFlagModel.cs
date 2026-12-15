namespace Models.Models.CharacterVehicleTrunkModel;

public class ChangeVehicleTrunkEmptyFlagModel
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly OccupiedCharacterSlotsModel _occupiedCharacterSlotsModel; //Field offset: 0x18

	public ChangeVehicleTrunkEmptyFlagModel(WorldEntitiesModel worldEntitiesModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel) { }

	public void SetVehicleTrunkIsEmptyFlag(VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel, bool value) { }

	public void SetVehicleTrunkIsEmptyFlag(IPrimitiveModel<Boolean> isTrunkEmptyModel, bool value) { }

	private bool TryGetVehicleEmptyFlagModel(VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel, out IPrimitiveModel<Boolean>& isTrunkEmptyModel) { }

	public void UpdateVehicleTrunkIsEmptyFlag(VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel) { }

}

