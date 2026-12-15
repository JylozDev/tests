namespace Game.Battle.Map;

public class MapSettlementNameReportInteractableUpdater : IUpdater
{
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x10
	private readonly CompositeButtonView _button; //Field offset: 0x18
	private bool _isInteractable; //Field offset: 0x20

	public MapSettlementNameReportInteractableUpdater(GeneralContextActionRules contextActionRules, CompositeButtonView button) { }

	private void SetInteractable(bool isInteractable) { }

	public override void Update() { }

}

