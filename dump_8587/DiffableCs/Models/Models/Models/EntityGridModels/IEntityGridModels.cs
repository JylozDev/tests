namespace Models.Models.EntityGridModels;

[DefaultMember("Item")]
public interface IEntityGridModels
{

	public EntityGridModel Item
	{
		 get { } //Length: 0
	}

	public EntityGridModel get_Item(ReplicationGridLayer replicationGridLayer) { }

}

