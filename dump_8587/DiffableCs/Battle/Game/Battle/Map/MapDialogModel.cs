namespace Game.Battle.Map;

public class MapDialogModel : ScreenModel
{
	[CompilerGenerated]
	private Nullable<Vector2> <StartPosition>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<Vector3> <MarkerPosition>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private IMapMarkerModel <MapInfoModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private IMapMarkerModel <InfoModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly MapObjectivesModel <MapObjectivesModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TooltipMarginModel <Margin>k__BackingField; //Field offset: 0x50

	public IMapMarkerModel InfoModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IMapMarkerModel MapInfoModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MapObjectivesModel MapObjectivesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TooltipMarginModel Margin
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<Vector3> MarkerPosition
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Vector2> StartPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public MapDialogModel() { }

	[CompilerGenerated]
	public IMapMarkerModel get_InfoModel() { }

	[CompilerGenerated]
	public IMapMarkerModel get_MapInfoModel() { }

	[CompilerGenerated]
	public MapObjectivesModel get_MapObjectivesModel() { }

	[CompilerGenerated]
	public TooltipMarginModel get_Margin() { }

	[CompilerGenerated]
	public Nullable<Vector3> get_MarkerPosition() { }

	[CompilerGenerated]
	public Nullable<Vector2> get_StartPosition() { }

	[CompilerGenerated]
	public void set_InfoModel(IMapMarkerModel value) { }

	[CompilerGenerated]
	public void set_MapInfoModel(IMapMarkerModel value) { }

	[CompilerGenerated]
	public void set_MarkerPosition(Nullable<Vector3> value) { }

	[CompilerGenerated]
	public void set_StartPosition(Nullable<Vector2> value) { }

}

