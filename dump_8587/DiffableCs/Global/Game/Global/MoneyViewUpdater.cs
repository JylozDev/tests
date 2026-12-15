namespace Game.Global;

public class MoneyViewUpdater : IStoppedUpdater
{
	[IsReadOnly]
	private struct FlyingPopup
	{
		public readonly IDisposableContent<ResourcePopupView> Content; //Field offset: 0x0
		public readonly int Delta; //Field offset: 0x8

		public FlyingPopup(IDisposableContent<ResourcePopupView> content, int delta) { }

	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"value", "popup"})]
	private readonly Func<ValueTuple`2<Int32, Nullable`1<Int32>>> _getValue; //Field offset: 0x10
	private readonly MoneyView _view; //Field offset: 0x18
	private readonly Currency _currency; //Field offset: 0x20
	private readonly IComponentInstantiateContent<ResourcePopupView> _popupContent; //Field offset: 0x28
	private readonly List<FlyingPopup> _popups; //Field offset: 0x30
	private bool _wasStarted; //Field offset: 0x38
	private int _wasValue; //Field offset: 0x3C
	private int _flyingAmount; //Field offset: 0x40

	public MoneyViewUpdater(Func<ValueTuple`2<Int32, Nullable`1<Int32>>> getValue, MoneyView view, Currency currency, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable) { }

	private void PlayPopup(int delta) { }

	private void ReleaseFinishedPopups() { }

	public override void Stop() { }

	public override void Update() { }

}

