namespace Game.Global;

public class RealmsInfoModel
{
	private readonly Dictionary<String, Dictionary`2<RealmTypeDescription, RegionRealms>> _realmsByRegion; //Field offset: 0x10
	[CompilerGenerated]
	private RealmEntry <SearchResult>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RealmEntry <SelectedRealm>k__BackingField; //Field offset: 0x20

	public RealmEntry SearchResult
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealmEntry SelectedRealm
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealmsInfoModel(IEnumerable<String> regions) { }

	[CompilerGenerated]
	public RealmEntry get_SearchResult() { }

	[CompilerGenerated]
	public RealmEntry get_SelectedRealm() { }

	public RegionRealms GetRegionRealms(string region, RealmTypeDescription realmType) { }

	[CompilerGenerated]
	public void set_SearchResult(RealmEntry value) { }

	[CompilerGenerated]
	public void set_SelectedRealm(RealmEntry value) { }

}

