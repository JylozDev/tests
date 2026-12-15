namespace Game.Battle.Ui.HUD;

public class BattleCryptoUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public IBattleEntitiesModel battleEntitiesModel; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal ValueTuple<Int32, Nullable`1<Int32>> <.ctor>b__0() { }

	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly MoneyView _view; //Field offset: 0x18
	private readonly MoneyViewUpdater _moneyUpdater; //Field offset: 0x20
	private readonly ScreenOpenChecker _screensToShowChecker; //Field offset: 0x28
	private bool _wasActive; //Field offset: 0x30

	public BattleCryptoUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, MoneyView view, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable) { }

	private bool NeedShow() { }

	private void StopMoneyUpdater() { }

	public override void Update() { }

}

