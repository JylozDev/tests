namespace Game.Battle.UiUpdater;

public class BattleSimpleInventoryTooltipContextAdapter : SimpleInventoryTooltipContextAdapter
{
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x58
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x60
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x68

	public virtual bool IsVehicleActive
	{
		 get { } //Length: 63
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"StatName", "StatValue", "Enabled"})]
	public virtual IReadOnlyList<ValueTuple`3<String, String, Boolean>> ItemStatsStrings
	{
		 get { } //Length: 366
	}

	public virtual VehicleCharacteristicTooltipData UpgradeStats
	{
		 get { } //Length: 74
	}

	public virtual TooltipContextVehicle VehicleStats
	{
		 get { } //Length: 63
	}

	public BattleSimpleInventoryTooltipContextAdapter(GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent) { }

	public virtual bool get_IsVehicleActive() { }

	public virtual IReadOnlyList<ValueTuple`3<String, String, Boolean>> get_ItemStatsStrings() { }

	public virtual VehicleCharacteristicTooltipData get_UpgradeStats() { }

	public virtual TooltipContextVehicle get_VehicleStats() { }

}

