namespace Game.Battle.EntityModel.Helicopter.Models;

public class HelicopterEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly HelicopterModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HelicopterClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public HelicopterClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterEntityModel(int id, HelicopterModel serverModel) { }

	[CompilerGenerated]
	public HelicopterClientModel get_ClientModel() { }

	[CompilerGenerated]
	public HelicopterModel get_ServerModel() { }

}

