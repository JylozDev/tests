namespace Game.Battle.UiUpdater;

public class BattleTooltipUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IDisposableContent<ItemTooltipView> _tooltipContent; //Field offset: 0x28
	private TooltipModel _tooltipModel; //Field offset: 0x30

	public BattleTooltipUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private static IDisposableContent<ItemTooltipView> CreateTooltipContent(DeviceId deviceId, Transform dialogContainer, GlobalScreenContent globalScreenContent) { }

	protected virtual void Dispose() { }

	public BattleTooltipUpdater Init(TooltipModel tooltipModel, GlobalModel globalModel, BattleModel battleModel, Transform dialogContainer, InputActions inputActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, CurrentInventoryModel currentInventoryModel, IRegisterDisposable registerDisposable, IDisposableContent<ItemTooltipView> disposableTooltipContent = null) { }

	protected virtual void OnUpdate() { }

}

