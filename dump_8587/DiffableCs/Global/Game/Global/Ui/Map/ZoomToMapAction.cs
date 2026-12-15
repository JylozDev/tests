namespace Game.Global.Ui.Map;

public class ZoomToMapAction : IMapAction
{
	[CompilerGenerated]
	private readonly MapPosition <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <NormalizedZoom>k__BackingField; //Field offset: 0x18

	public float NormalizedZoom
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public MapPosition Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ZoomToMapAction(MapPosition position, float normalizedZoom) { }

	[CompilerGenerated]
	public float get_NormalizedZoom() { }

	[CompilerGenerated]
	public MapPosition get_Position() { }

}

