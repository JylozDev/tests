namespace Game.Global.TooltipMini;

public class TooltipMiniContextDescriptionViewUpdater : IUpdater
{
	private readonly SlotTooltipMiniView _tooltipView; //Field offset: 0x10
	private readonly TooltipMiniModel _tooltipModel; //Field offset: 0x18
	private TooltipMiniContext _context; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"statName", "statValue"})]
	private readonly List<ValueTuple`2<LocalizedString, String>> _cacheProtectionData; //Field offset: 0x28

	public TooltipMiniContextDescriptionViewUpdater(SlotTooltipMiniView tooltipView, TooltipMiniModel tooltipModel) { }

	public override void Update() { }

}

