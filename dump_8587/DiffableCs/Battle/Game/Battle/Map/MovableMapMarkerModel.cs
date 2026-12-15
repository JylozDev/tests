namespace Game.Battle.Map;

public class MovableMapMarkerModel : IMovableMapMarkerModel, IMapMarkerModel
{
	[CompilerGenerated]
	private readonly MapMarkerType <MarkerType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IRotationModel <RotationModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsRad>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPositionModel <MovementModel>k__BackingField; //Field offset: 0x28

	public override bool IsRad
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override MapMarkerType MarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	private IPositionModel MovementModel
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public override Vector3 Position
	{
		 get { } //Length: 178
	}

	public override IRotationModel RotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MovableMapMarkerModel(MapMarkerType markerType, IPositionModel movementModel, IRotationModel rotationModel, bool isRad) { }

	[CompilerGenerated]
	public override bool get_IsRad() { }

	[CompilerGenerated]
	public override MapMarkerType get_MarkerType() { }

	[CompilerGenerated]
	private IPositionModel get_MovementModel() { }

	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public override IRotationModel get_RotationModel() { }

}

