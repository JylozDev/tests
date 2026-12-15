namespace Game.Battle.Entities.Grenade.Models;

public class GrenadeEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly GrenadeModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly GrenadeClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public GrenadeClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeEntityModel(int id, GrenadeModel serverModel) { }

	[CompilerGenerated]
	public GrenadeClientModel get_ClientModel() { }

	[CompilerGenerated]
	public GrenadeModel get_ServerModel() { }

}

