namespace Game.Global.UI.Tooltip;

public abstract class BaseTooltipViewUpdater : UpdaterPoolItem, IUpdater
{
	protected ItemTooltipView _tooltipView; //Field offset: 0x20
	protected TooltipModel _tooltipModel; //Field offset: 0x28
	private InputAction _splitInputAction; //Field offset: 0x30
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x40
	private IWeaponDamage _currentDescription; //Field offset: 0x48
	private readonly List<Vector2> _damagePoints; //Field offset: 0x50
	private readonly Text<Int32> _lockOnPlayerPosition; //Field offset: 0x58

	protected BaseTooltipViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private static VehiclePart GetVehiclePart(CarUpgradesHolderTypeDescription description) { }

	protected void InitBase(ItemTooltipView tooltipView, TooltipModel tooltipModel, InputAction splitInputAction, GlobalScreenContent globalScreenContent) { }

	private void InitCarUpgrade(ITooltipContextAdapter adapter) { }

	private void InitDurability(ITooltipContextAdapter adapter) { }

	private void InitFurniture(ITooltipContextAdapter adapter) { }

	private void InitStats(ITooltipContextAdapter adapter) { }

	protected void InitTooltipView(ITooltipContextAdapter _adapter) { }

	private void InitVehicle(ITooltipContextAdapter adapter) { }

	protected virtual void OnUpdate() { }

	private void UpdateArmor(ITooltipContextAdapter adapter) { }

	private void UpdateCost(ITooltipContextAdapter adapter) { }

	private void UpdateCumulativeProgress(ITooltipContextAdapter adapter) { }

	private void UpdateDamageGraph(ITooltipContextAdapter adapter) { }

	private void UpdateDescription(ITooltipContextAdapter adapter) { }

	private void UpdateHint(ITooltipContextAdapter adapter) { }

	protected void UpdateTooltipView(ITooltipContextAdapter _adapter) { }

	private void UpdateWarnings(ITooltipContextAdapter adapter) { }

}

