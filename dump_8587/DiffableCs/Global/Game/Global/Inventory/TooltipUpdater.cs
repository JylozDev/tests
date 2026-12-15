namespace Game.Global.Inventory;

public class TooltipUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public TooltipModel tooltipModel; //Field offset: 0x10
		public IDisposableContent<ItemTooltipView> tooltipContent; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly CompositeUpdater _updater; //Field offset: 0x10

	public TooltipUpdater(TooltipModel tooltipModel, GlobalModel globalModel, Transform dialogContainer, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, InputActions inputActions, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private static IDisposableContent<ItemTooltipView> CreateTooltipContent(DeviceId deviceId, Transform dialogContainer, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

