namespace Game.Global.SkinCenter.UI.ViewUpdaters;

public class SkinCenterCoinsViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public List<IDisposableContent`1<SkinCenterCoinsPackView>> coinPacks; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterContainerView _coinsContainerView; //Field offset: 0x18
	private readonly PaymentsModel _paymentsModel; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Pack", "Transaction", "View"})]
	private readonly List<ValueTuple`3<CryptoCoinsPackDescription, TransactionDescription, SkinCenterCoinsPackView>> _purchasablePacks; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30
	private int _storeInfoVersion; //Field offset: 0x34

	public SkinCenterCoinsViewUpdater(SkinCenterDialogModel dialogModel, ClickableItemsModel<CryptoCoinsPackDescription> clickableCoinsPacksModel, SkinCenterContainerView coinsContainerView, RectTransform packContainer, IComponentInstantiateContent<SkinCenterCoinsPackView> coinsPackContent, CryptoCoinsPackViewDescriptions cryptoCoinsPackViewDescriptions, PaymentsModel paymentsModel, IRegisterDisposable registerDisposable) { }

	private void ApplyStoreInfo() { }

	public override void Update() { }

}

