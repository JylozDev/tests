namespace Models.Models.Aoi.EntityAoi;

[DefaultMember("Item")]
public class EntityAoiModel
{
	private readonly Dictionary<ReplicationGridLayer, GridAreasModel> _grids; //Field offset: 0x10

	public GridAreasModel Item
	{
		 get { } //Length: 84
	}

	public EntityAoiModel(IReplicationGridLayers replicationGridLayers) { }

	public GridAreasModel get_Item(ReplicationGridLayer replicationGridLayer) { }

}

