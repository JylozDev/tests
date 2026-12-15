namespace Game.Battle.EntityModel.Roulette;

public class RouletteChipViewDescriptions : ViewDescriptions<RouletteChipDescription, RouletteChipViewDescription>
{
	[SerializeField]
	private AssetReference _myChipMarkerView; //Field offset: 0x28
	[CompilerGenerated]
	private PooledLoadedComponentContent<Transform> <MyChipMarkerView>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private AssetReference _dollyMarkerView; //Field offset: 0x38
	[CompilerGenerated]
	private PooledLoadedComponentContent<RouletteDollyView> <DollyMarkerView>k__BackingField; //Field offset: 0x40

	public private PooledLoadedComponentContent<RouletteDollyView> DollyMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<Transform> MyChipMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RouletteChipViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RouletteDollyView> get_DollyMarkerView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<Transform> get_MyChipMarkerView() { }

	[CompilerGenerated]
	private void set_DollyMarkerView(PooledLoadedComponentContent<RouletteDollyView> value) { }

	[CompilerGenerated]
	private void set_MyChipMarkerView(PooledLoadedComponentContent<Transform> value) { }

}

