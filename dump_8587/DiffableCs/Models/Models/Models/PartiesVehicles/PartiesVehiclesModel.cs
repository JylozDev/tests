namespace Models.Models.PartiesVehicles;

public class PartiesVehiclesModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Party", "PublicId", "PartyVehicle"})]
	private readonly Dictionary<Int32, ValueTuple`3<PartyModel, Int64, PartyVehicleModel>> _registrationsByVehicleId; //Field offset: 0x10

	public PartiesVehiclesModel() { }

	public bool RemovePartyVehicle(int vehicleEntityId, out PartyModel partyModel) { }

	public PartyVehicleModel SetPartyVehicle(long publicId, int vehicleEntityId, VehicleTypeDescription vehicleType, PartyModel partyModel, out PartyModel previousParty) { }

	public bool TryGetPartyVehicle(int vehicleId, out PartyVehicleModel partyVehicleModel) { }

}

