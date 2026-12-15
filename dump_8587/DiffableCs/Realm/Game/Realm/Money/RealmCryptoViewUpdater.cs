namespace Game.Realm.Money;

public class RealmCryptoViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public ICoinsReadonlyModel coinsModel; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal ValueTuple<Int32, Nullable`1<Int32>> <.ctor>b__0() { }

	}

	private readonly MoneyView _moneyView; //Field offset: 0x10
	private readonly MoneyViewUpdater _moneyUpdater; //Field offset: 0x18
	private readonly ScreenOpenChecker _screensToShowChecker; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28

	public RealmCryptoViewUpdater(GlobalModel globalModel, ICoinsReadonlyModel coinsModel, MoneyView moneyView, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

