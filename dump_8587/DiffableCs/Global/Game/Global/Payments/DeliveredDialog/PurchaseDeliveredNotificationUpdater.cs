namespace Game.Global.Payments.DeliveredDialog;

public class PurchaseDeliveredNotificationUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public Sprite icon; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal Sprite <ShowDialog>b__0() { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly PaymentsModel _paymentsModel; //Field offset: 0x18
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x20
	private readonly ProcessingScreenModel _processingScreenModel; //Field offset: 0x28
	private readonly LoadingModel _loadingModel; //Field offset: 0x30
	private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenContent; //Field offset: 0x38
	private readonly HashSet<String> _viewedOrderIds; //Field offset: 0x40
	private PurchaseModel _shownPurchase; //Field offset: 0x48
	private bool _isShownPurchaseViewed; //Field offset: 0x50

	public PurchaseDeliveredNotificationUpdater(GlobalModel globalModel, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenContent) { }

	private bool CanShowOnCurrentScreen() { }

	private void CloseViewedDialog() { }

	private void ConfirmDeliveriesWithoutDialog() { }

	private void ConfirmDelivery(string orderId) { }

	private PurchaseModel FindPurchaseToShow() { }

	private void OnDialogClosed() { }

	private void ShowDialog(PurchaseModel purchase) { }

	public override void Update() { }

	private void UpdateShownDialog() { }

}

