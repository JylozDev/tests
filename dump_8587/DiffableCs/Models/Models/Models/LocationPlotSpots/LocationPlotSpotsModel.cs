namespace Models.Models.LocationPlotSpots;

public class LocationPlotSpotsModel
{
	private readonly IPrimitiveModel<Int32> _spotsPresetIndex; //Field offset: 0x10
	private readonly Random _random; //Field offset: 0x18
	private readonly List<Int32> _spotIndexes; //Field offset: 0x20
	private readonly Dictionary<Int32, Int32> _listIndexes; //Field offset: 0x28
	private readonly HashSet<Int32> _lockedSpots; //Field offset: 0x30
	private LocationPlotSpotsPreset _preset; //Field offset: 0x38
	private int _freeSpotsCount; //Field offset: 0x40
	private WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x48
	private IReadOnlyList<Int32> _entityIdBySpotIndex; //Field offset: 0x50
	[CompilerGenerated]
	private int <SpotsCount>k__BackingField; //Field offset: 0x58

	public bool IsInited
	{
		 get { } //Length: 9
	}

	public private int SpotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public LocationPlotSpotsModel(IPrimitiveModel<Int32> spotsPresetIndex) { }

	private void AddUnlockBuilderPanel(int spotIndex) { }

	public bool get_IsInited() { }

	[CompilerGenerated]
	public int get_SpotsCount() { }

	public int GetEmptySpotIndex() { }

	public PlotSpotOrientedPoint GetSpot(int spotIndex) { }

	public void Init(LocationDescription location) { }

	public bool IsSpotLocked(int spotIndex) { }

	public bool IsSpotOccupied(int spotIndex) { }

	public void LockSpot(int spotIndex) { }

	public void OccupySpot(int spotIndex) { }

	public void RegisterFreeSpotsPanels(WorldEntitiesModel worldEntitiesModel, LocationDescription location) { }

	public void ReleaseSpot(int spotIndex) { }

	private void RemoveUnlockBuilderPanel(int spotIndex) { }

	[CompilerGenerated]
	private void set_SpotsCount(int value) { }

	private void Swap(int firstIndex, int secondIndex) { }

	public void UnlockSpot(int spotIndex) { }

}

