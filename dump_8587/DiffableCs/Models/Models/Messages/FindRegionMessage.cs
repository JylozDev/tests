namespace Models.Messages;

public class FindRegionMessage : Message
{
	private readonly IPrimitiveData<RegionClusterDescription> _cluster; //Field offset: 0x20

	public RegionClusterDescription Cluster
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FindRegionMessage(RegionClusterDescription cluster) { }

	public FindRegionMessage() { }

	public RegionClusterDescription get_Cluster() { }

	public virtual string get_Type() { }

}

