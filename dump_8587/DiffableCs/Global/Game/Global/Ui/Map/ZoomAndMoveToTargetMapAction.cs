namespace Game.Global.Ui.Map;

public class ZoomAndMoveToTargetMapAction : IMapAction
{
	public const float DefaultDuration = 0,5; //Field offset: 0x0
	[CompilerGenerated]
	private readonly MapPosition <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <NormalizedZoom>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <Instantly>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <Duration>k__BackingField; //Field offset: 0x20
	private readonly Action _onComplete; //Field offset: 0x28

	public float Duration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public bool Instantly
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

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

	public ZoomAndMoveToTargetMapAction(MapPosition position, float normalizedZoom, bool instantly, float duration, Action onComplete) { }

	[CompilerGenerated]
	public float get_Duration() { }

	[CompilerGenerated]
	public bool get_Instantly() { }

	[CompilerGenerated]
	public float get_NormalizedZoom() { }

	[CompilerGenerated]
	public MapPosition get_Position() { }

	public void OnComplete() { }

}

