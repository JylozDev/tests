namespace Game.Global.Party;

public class PartyVehiclesModel
{
	private PartyVehiclesData _partyVehiclesData; //Field offset: 0x10

	public PartyVehiclesModel() { }

	public bool Contains(int vehicleEntityId) { }

	public void SetData(PartyVehiclesData partyVehiclesData) { }

	public bool TryGetVehicleData(long publicId, out PartyVehicleData partyVehicleData) { }

}

