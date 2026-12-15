namespace Client.Models.LocationBuilderPlotSlotCollidersModel;

public interface ILocationBuilderPlotSlotCollidersModel
{

	public CollidersIdData CompoundWall
	{
		 get { } //Length: 0
	}

	public CollidersIdData MainBuilding
	{
		 get { } //Length: 0
	}

	public CollidersIdData get_CompoundWall() { }

	public CollidersIdData get_MainBuilding() { }

	public CollidersIdData OutBuilding(OutbuildingSlotDescription slot) { }

}

