namespace Models.References.Realm;

[BinarySerializable]
public class SectorParams
{
	[CompilerGenerated]
	private readonly Func<TierDescription> <TierFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsEnabled>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <BuyerSectorModifier>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<SettlementDescription, LocationDescription>> <LocationsLazy>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>>> <BuildingsLazy>k__BackingField; //Field offset: 0x28

	public IReadOnlyDictionary<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>> Buildings
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>>> BuildingsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float BuyerSectorModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<SettlementDescription, LocationDescription> Locations
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<SettlementDescription, LocationDescription>> LocationsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TierDescription Tier
	{
		 get { } //Length: 37
	}

	public Func<TierDescription> TierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SectorParams(Func<TierDescription> tierFunc, bool isEnabled, float buyerSectorModifier, Lazy<IReadOnlyDictionary`2<SettlementDescription, LocationDescription>> locationsLazy, Lazy<IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>>> buildingsLazy) { }

	public IReadOnlyDictionary<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>> get_Buildings() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>>> get_BuildingsLazy() { }

	[CompilerGenerated]
	public float get_BuyerSectorModifier() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	public IReadOnlyDictionary<SettlementDescription, LocationDescription> get_Locations() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<SettlementDescription, LocationDescription>> get_LocationsLazy() { }

	public TierDescription get_Tier() { }

	[CompilerGenerated]
	public Func<TierDescription> get_TierFunc() { }

}

