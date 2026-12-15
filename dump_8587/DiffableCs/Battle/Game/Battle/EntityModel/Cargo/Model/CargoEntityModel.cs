namespace Game.Battle.EntityModel.Cargo.Model;

public class CargoEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly CargoModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CargoClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public CargoClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoEntityModel(int id, CargoModel serverModel) { }

	[CompilerGenerated]
	public CargoClientModel get_ClientModel() { }

	[CompilerGenerated]
	public CargoModel get_ServerModel() { }

}

