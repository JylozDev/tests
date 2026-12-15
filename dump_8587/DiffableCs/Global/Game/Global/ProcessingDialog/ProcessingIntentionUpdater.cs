namespace Game.Global.ProcessingDialog;

public class ProcessingIntentionUpdater : IUpdater
{
	private readonly ProcessingScreenModel _screenModel; //Field offset: 0x10
	private readonly PaymentsModel _paymentsModel; //Field offset: 0x18
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly Dictionary<PurchaseModel, Int64> _purchaseBlockingStartTimes; //Field offset: 0x30
	private long _openedTime; //Field offset: 0x38

	public ProcessingIntentionUpdater(ProcessingScreenModel screenModel, PaymentsModel paymentsModel, ISteamAdapter steamAdapter, INow now) { }

	private bool HasBlockingPurchase(long now) { }

	public override void Update() { }

}

