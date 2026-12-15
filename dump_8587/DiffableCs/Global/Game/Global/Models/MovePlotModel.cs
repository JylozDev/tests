namespace Game.Global.Models;

public class MovePlotModel
{
	private readonly RegionUserClientData _regionUserData; //Field offset: 0x10
	public long RaidLockEndTs; //Field offset: 0x18

	public SettlementDescription MovePlotTargetSettlement
	{
		 get { } //Length: 91
	}

	public int MovePlotTargetSpotIndex
	{
		 get { } //Length: 91
	}

	public MovePlotModel(RegionUserClientData regionUserData) { }

	public SettlementDescription get_MovePlotTargetSettlement() { }

	public int get_MovePlotTargetSpotIndex() { }

}

