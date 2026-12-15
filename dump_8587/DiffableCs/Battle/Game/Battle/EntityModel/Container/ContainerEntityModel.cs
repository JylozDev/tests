namespace Game.Battle.EntityModel.Container;

public class ContainerEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly ContainerModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ClientContainerModel <ClientModel>k__BackingField; //Field offset: 0x20

	public ClientContainerModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContainerModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContainerEntityModel(int id, ContainerModel serverModel, LocationBuildingDescription building) { }

	[CompilerGenerated]
	public ClientContainerModel get_ClientModel() { }

	[CompilerGenerated]
	public ContainerModel get_ServerModel() { }

}

