namespace Game.Global.RegionSwitch;

public class RegionSwitchStateModel
{
	public RegionClusterDescription CurrentRegion; //Field offset: 0x10
	public RegionClusterDescription PendingRegion; //Field offset: 0x18

	public RegionSwitchStateModel() { }

}

