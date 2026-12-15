namespace Game.Battle.VendorTree;

public class VendorTreeDialogInputHandler : IUpdater
{
	[CompilerGenerated]
	private struct <OnUnlockButtonClick>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public VendorTreeDialogInputHandler <>4__this; //Field offset: 0x28
		private VendorTreeNodeDescription <node>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly VendorTreeDialogModel _model; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleUISoundModel _battleUiSoundModel; //Field offset: 0x20
	private readonly IRoomConnection _roomConnection; //Field offset: 0x28
	private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38
	private readonly VendorTreeTooltipView _tooltipView; //Field offset: 0x40
	private readonly IUpdater _updaters; //Field offset: 0x48
	private bool _isInProgress; //Field offset: 0x50

	public VendorTreeDialogInputHandler(VendorTreeDialogModel model, GlobalModel globalModel, BattleUISoundModel battleUiSoundModel, IRoomConnection roomConnection, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, InputActions inputActions, ClickableItemsModel<VendorTreeNodeDescription> clickableItemsModel, LocalizationKeys localizationKeys, VendorTreeDialogView view, VendorTreeTooltipView tooltipView) { }

	private void ApplyCashPriceDelta(VendorTreeNodeDescription node) { }

	private void CloseDialog() { }

	private void OnBackClicked() { }

	private void OnBackgroundClick() { }

	private void OnNodeClick(VendorTreeNodeDescription description) { }

	[AsyncStateMachine(typeof(<OnUnlockButtonClick>d__11))]
	private void OnUnlockButtonClick() { }

	public override void Update() { }

}

