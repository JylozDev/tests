namespace Game.Global;

public class RegionsInfoModel
{
	private readonly ReadOnlyDictionaryNonAlloc<String, RegionInfo> _regionInfosByRegionId; //Field offset: 0x10
	private readonly List<RegionInfo> _regionInfos; //Field offset: 0x18
	[CompilerGenerated]
	private bool <NeedUpdate>k__BackingField; //Field offset: 0x20

	public ValueCollection<String, RegionInfo> Infos
	{
		 get { } //Length: 68
	}

	public bool NeedUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RegionsInfoModel(IReadOnlyDictionary<String, IReadOnlyList`1<String>> regionUrls) { }

	public bool AllRegionPingWasAttempted() { }

	public bool AllRegionsPinged() { }

	public RegionInfo FindRegionWithLowestPing() { }

	public ValueCollection<String, RegionInfo> get_Infos() { }

	[CompilerGenerated]
	public bool get_NeedUpdate() { }

	[CompilerGenerated]
	public void set_NeedUpdate(bool value) { }

}

