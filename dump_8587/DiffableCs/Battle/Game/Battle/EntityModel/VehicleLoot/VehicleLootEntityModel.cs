namespace Game.Battle.EntityModel.VehicleLoot;

public class VehicleLootEntityModel : EntityModel
{
	public readonly VehicleLootModel ServerModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly VehicleLootClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public VehicleLootClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleLootEntityModel(int id, VehicleLootModel serverModel) { }

	[CompilerGenerated]
	public VehicleLootClientModel get_ClientModel() { }

}

