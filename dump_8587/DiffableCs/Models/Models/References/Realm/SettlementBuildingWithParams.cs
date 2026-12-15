namespace Models.References.Realm;

[BinarySerializable]
public class SettlementBuildingWithParams
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public SettlementBuildingDescription settlementBuilding; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal SettlementBuildingDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly Func<SettlementBuildingDescription> <SettlementBuildingFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SettlementBuildingParams <SettlementBuildingParams>k__BackingField; //Field offset: 0x18

	public SettlementBuildingDescription SettlementBuilding
	{
		 get { } //Length: 37
	}

	public Func<SettlementBuildingDescription> SettlementBuildingFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementBuildingParams SettlementBuildingParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementBuildingWithParams(Func<SettlementBuildingDescription> settlementBuildingFunc, SettlementBuildingParams settlementBuildingParams) { }

	public SettlementBuildingDescription get_SettlementBuilding() { }

	[CompilerGenerated]
	public Func<SettlementBuildingDescription> get_SettlementBuildingFunc() { }

	[CompilerGenerated]
	public SettlementBuildingParams get_SettlementBuildingParams() { }

	public static SettlementBuildingWithParams New(SettlementBuildingDescription settlementBuilding, SettlementBuildingBonusDescription bonus) { }

}

