namespace Game.Battle.Entities.KinematicObjectsController.Models;

public class KinematicObjectsControllerEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly KinematicObjectsControllerModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly KinematicObjectsControllerClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public KinematicObjectsControllerClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerEntityModel(int id, KinematicObjectsControllerModel serverModel, KinematicObjectsControllerNormalizedPositionModel normalizedPositionModel) { }

	[CompilerGenerated]
	public KinematicObjectsControllerClientModel get_ClientModel() { }

	[CompilerGenerated]
	public KinematicObjectsControllerModel get_ServerModel() { }

}

