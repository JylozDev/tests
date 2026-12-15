namespace Game.Battle.Map;

public class AreaMapMarkerModel : IMapMarkerModel
{
	private readonly IPositionModel _positionModel; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MapMarkerType <MarkerType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector2 <Size>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly IRotationModel <RotationModel>k__BackingField; //Field offset: 0x28

	public override MapMarkerType MarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override Vector3 Position
	{
		 get { } //Length: 49
	}

	public IRotationModel RotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector2 Size
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public AreaMapMarkerModel(IPositionModel positionModel, IRotationModel rotationModel, MapMarkerType markerType, Vector2 size) { }

	[CompilerGenerated]
	public override MapMarkerType get_MarkerType() { }

	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public IRotationModel get_RotationModel() { }

	[CompilerGenerated]
	public Vector2 get_Size() { }

}

