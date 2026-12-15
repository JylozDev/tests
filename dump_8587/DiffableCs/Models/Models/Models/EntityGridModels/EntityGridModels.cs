namespace Models.Models.EntityGridModels;

[DefaultMember("Item")]
public class EntityGridModels : IEntityGridModels
{
	private readonly Dictionary<ReplicationGridLayer, EntityGridModel> _models; //Field offset: 0x10

	public override EntityGridModel Item
	{
		 get { } //Length: 84
	}

	public EntityGridModels(IReplicationGridLayers replicationGridLayers) { }

	public override EntityGridModel get_Item(ReplicationGridLayer replicationGridLayer) { }

}

