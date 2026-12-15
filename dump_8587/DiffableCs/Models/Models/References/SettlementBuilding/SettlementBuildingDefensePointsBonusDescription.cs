namespace Models.References.SettlementBuilding;

[BinarySerializable]
public class SettlementBuildingDefensePointsBonusDescription
{
	[CompilerGenerated]
	private readonly int <MainBuildingPoints>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <OutbuildingPoints>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <CompoundWallPoints>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <SettlementLocationEntityPoints>k__BackingField; //Field offset: 0x1C

	public int CompoundWallPoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MainBuildingPoints
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int OutbuildingPoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SettlementLocationEntityPoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SettlementBuildingDefensePointsBonusDescription(int mainBuildingPoints, int outbuildingPoints, int compoundWallPoints, int settlementLocationEntityPoints) { }

	[CompilerGenerated]
	public int get_CompoundWallPoints() { }

	[CompilerGenerated]
	public int get_MainBuildingPoints() { }

	[CompilerGenerated]
	public int get_OutbuildingPoints() { }

	[CompilerGenerated]
	public int get_SettlementLocationEntityPoints() { }

}

