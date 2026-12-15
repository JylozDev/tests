namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogTabsInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public GlobalUISoundModel uiSoundModel; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	private readonly CurrencyExchangeDialogModel _dialogModel; //Field offset: 0x10
	private readonly TabData<Tab> _currentTab; //Field offset: 0x18
	private readonly TabData<GraphTab> _currentGraphTab; //Field offset: 0x20
	private readonly IUpdater[] _updaters; //Field offset: 0x28

	public CurrencyExchangeDialogTabsInputUpdater(CurrencyExchangeDialogModel dialogModel, CurrencyExchangeDialogView dialogView, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

