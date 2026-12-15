namespace Game.Battle.EntityModel.Car;

public class CarEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly CarModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CarClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public CarClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarEntityModel(int id, CarModel serverModel) { }

	[CompilerGenerated]
	public CarClientModel get_ClientModel() { }

	[CompilerGenerated]
	public CarModel get_ServerModel() { }

}

