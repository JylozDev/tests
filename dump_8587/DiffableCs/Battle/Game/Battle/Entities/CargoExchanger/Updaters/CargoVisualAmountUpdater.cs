namespace Game.Battle.Entities.CargoExchanger.Updaters;

public class CargoVisualAmountUpdater : IUpdater
{
	private readonly CargoExchangerModel _cargoExchangerModel; //Field offset: 0x10
	private readonly CargoExchangerView _cargoExchangerView; //Field offset: 0x18
	private readonly CargoViewDescriptions _cargoViewDescriptions; //Field offset: 0x20
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x28
	private readonly HashSet<Int32> _cargosToLoad; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"cargoDescription", "disposableCargo"})]
	private readonly List<ValueTuple`2<CargoDescription, IDisposableContent`1<CargoView>>> _indexedCargoDescriptions; //Field offset: 0x38
	private int _cargoAmount; //Field offset: 0x40

	public CargoVisualAmountUpdater(CargoExchangerModel cargoExchangerModel, ScopesLoadingModel scopesLoadingModel, CargoViewDescriptions cargoViewDescriptions, CargoExchangerView cargoExchangerView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private bool <Update>b__8_0(int i) { }

	private void Dispose() { }

	public override void Update() { }

}

