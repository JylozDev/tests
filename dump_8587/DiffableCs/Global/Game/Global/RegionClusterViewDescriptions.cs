namespace Game.Global;

public class RegionClusterViewDescriptions : ViewDescriptions<RegionClusterDescription, RegionClusterViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<RegionClusterDescription> <FallbackRegion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private int <MaxPingWhenNotAllRegionsPinged>k__BackingField; //Field offset: 0x30
	private readonly Dictionary<String, String> _regionIdByCountry; //Field offset: 0x38

	public private IdentifiedProperty<RegionClusterDescription> FallbackRegion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int MaxPingWhenNotAllRegionsPinged
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public RegionClusterViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public IdentifiedProperty<RegionClusterDescription> get_FallbackRegion() { }

	[CompilerGenerated]
	public int get_MaxPingWhenNotAllRegionsPinged() { }

	public string GetRegionIdByCountry(string country) { }

	[CompilerGenerated]
	private void set_FallbackRegion(IdentifiedProperty<RegionClusterDescription> value) { }

	[CompilerGenerated]
	private void set_MaxPingWhenNotAllRegionsPinged(int value) { }

}

