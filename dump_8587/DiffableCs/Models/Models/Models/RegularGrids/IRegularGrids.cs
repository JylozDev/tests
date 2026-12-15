namespace Models.Models.RegularGrids;

public interface IRegularGrids
{

	public Dictionary<ReplicationGridLayer, IRegularGrid> Grids
	{
		 get { } //Length: 0
	}

	public Dictionary<ReplicationGridLayer, IRegularGrid> get_Grids() { }

}

