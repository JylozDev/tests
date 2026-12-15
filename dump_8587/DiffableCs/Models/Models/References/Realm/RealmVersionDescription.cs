namespace Models.References.Realm;

[BinarySerializable]
public class RealmVersionDescription
{
	[CompilerGenerated]
	private readonly VendorTreeNodeWithParams[] <VendorTreeNodes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SectorWithParams[] <Sectors>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TierWithParams[] <Tiers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SectorNeighboursWithParams[] <SectorNeighbours>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly SettlementBuildingWithParams[] <SettlementBuildings>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly RealmParams <RealmParams>k__BackingField; //Field offset: 0x38

	public RealmParams RealmParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SectorNeighboursWithParams[] SectorNeighbours
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SectorWithParams[] Sectors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementBuildingWithParams[] SettlementBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TierWithParams[] Tiers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeNodeWithParams[] VendorTreeNodes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmVersionDescription(VendorTreeNodeWithParams[] vendorTreeNodes, SectorWithParams[] sectors, TierWithParams[] tiers, SectorNeighboursWithParams[] sectorNeighbours, SettlementBuildingWithParams[] settlementBuildings, RealmParams realmParams) { }

	[CompilerGenerated]
	public RealmParams get_RealmParams() { }

	[CompilerGenerated]
	public SectorNeighboursWithParams[] get_SectorNeighbours() { }

	[CompilerGenerated]
	public SectorWithParams[] get_Sectors() { }

	[CompilerGenerated]
	public SettlementBuildingWithParams[] get_SettlementBuildings() { }

	[CompilerGenerated]
	public TierWithParams[] get_Tiers() { }

	[CompilerGenerated]
	public VendorTreeNodeWithParams[] get_VendorTreeNodes() { }

}

