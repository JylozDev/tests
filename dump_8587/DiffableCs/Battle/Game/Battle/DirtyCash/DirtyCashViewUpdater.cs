namespace Game.Battle.DirtyCash;

public class DirtyCashViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public DirtyCashModel dirtyCashModel; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal ValueTuple<Int32, Nullable`1<Int32>> <.ctor>b__0() { }

	}

	private readonly DirtyCashModel _dirtyCashModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly MoneyView _dirtyCashView; //Field offset: 0x20
	private readonly MoneyViewUpdater _moneyUpdater; //Field offset: 0x28
	private LoadingState _wasLoadingState; //Field offset: 0x30
	private bool _wasHasAmount; //Field offset: 0x34

	public DirtyCashViewUpdater(DirtyCashModel dirtyCashModel, GlobalUISoundModel uiSoundModel, IComponentInstantiateContent<ResourcePopupView> resourcePopupContent, MoneyView dirtyCashView, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

	private void UpdateChangedAmount() { }

	private void UpdateLoadingState() { }

}

