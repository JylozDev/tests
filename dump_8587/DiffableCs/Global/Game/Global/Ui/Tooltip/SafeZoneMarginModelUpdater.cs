namespace Game.Global.UI.Tooltip;

public class SafeZoneMarginModelUpdater : IUpdater
{
	private readonly TooltipMarginModel _model; //Field offset: 0x10
	private readonly RectTransform _safeZone; //Field offset: 0x18
	private readonly RectTransform _parent; //Field offset: 0x20
	private readonly Vector3[] _fourCornersArray; //Field offset: 0x28

	public SafeZoneMarginModelUpdater(TooltipMarginModel model, RectTransform safeZone) { }

	public override void Update() { }

}

