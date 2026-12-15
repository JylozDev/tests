namespace Models.Models.RegularGrids;

public class RegularGrids : IRegularGrids
{
	private readonly Dictionary<ReplicationGridLayer, IRegularGrid> _grids; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<ReplicationGridLayer, IRegularGrid> <Grids>k__BackingField; //Field offset: 0x18

	public override Dictionary<ReplicationGridLayer, IRegularGrid> Grids
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegularGrids(LocationDescription location, IReplicationGridLayers replicationGridLayers) { }

	[CompilerGenerated]
	public override Dictionary<ReplicationGridLayer, IRegularGrid> get_Grids() { }

}

