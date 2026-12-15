namespace Models.Replication.EntitiesParams;

public class EntitiesParamsModel
{
	private readonly Dictionary<Int32, ValueTuple`2<PlotSlotDescription, Int32>> _plotKinematicObjectsControllers; //Field offset: 0x10
	private readonly Dictionary<Int32, CarDescription> _cars; //Field offset: 0x18
	private readonly Dictionary<Int32, HelicopterDescription> _helicopters; //Field offset: 0x20
	private readonly Dictionary<Int32, CarTrunkDescription> _carTrunks; //Field offset: 0x28
	private readonly Dictionary<Int32, HelicopterTrunkDescription> _helicopterTrunks; //Field offset: 0x30
	private readonly Dictionary<Int32, CargoDescription> _cargos; //Field offset: 0x38
	private readonly Dictionary<Int32, PlotSlotDescription> _plots; //Field offset: 0x40
	private readonly Dictionary<Int32, GrenadeDescription> _grenades; //Field offset: 0x48
	private readonly Dictionary<Int32, StorageDescription> _storageInventories; //Field offset: 0x50
	private readonly Dictionary<Int32, PlotContainerDescription> _plotContainerInventories; //Field offset: 0x58
	private readonly Dictionary<Int32, DefenseBlockDescription> _plotBuildingDefenseBlocks; //Field offset: 0x60
	private readonly Dictionary<Int32, BuilderLootDescription> _builderLootInventories; //Field offset: 0x68

	public IReadOnlyDictionary<Int32, BuilderLootDescription> BuilderLootInventories
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, CargoDescription> Cargos
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, CarDescription> Cars
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, CarTrunkDescription> CarTrunks
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, GrenadeDescription> Grenades
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, HelicopterDescription> Helicopters
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, HelicopterTrunkDescription> HelicopterTrunks
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, DefenseBlockDescription> PlotBuildingDefenseBlocks
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, PlotContainerDescription> PlotContainerInventories
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, ValueTuple`2<PlotSlotDescription, Int32>> PlotKinematicObjectsControllers
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, PlotSlotDescription> Plots
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int32, StorageDescription> StorageInventories
	{
		 get { } //Length: 5
	}

	public EntitiesParamsModel() { }

	public void AddBuilderLootInventory(int id, BuilderLootDescription description) { }

	public void AddCar(int id, CarDescription description) { }

	public void AddCargo(int id, CargoDescription description) { }

	public void AddCarTrunk(int id, CarTrunkDescription description) { }

	public void AddGrenade(int id, GrenadeDescription description) { }

	public void AddHelicopter(int id, HelicopterDescription description) { }

	public void AddHelicopterTrunk(int id, HelicopterTrunkDescription description) { }

	public void AddPlot(int id, PlotSlotDescription description) { }

	public void AddPlotBuildingDefenseBlock(int id, DefenseBlockDescription description) { }

	public void AddPlotContainerInventory(int id, PlotContainerDescription description) { }

	public void AddPlotKinematicObjectsController(int id, ValueTuple<PlotSlotDescription, Int32> value) { }

	public void AddStorageInventory(int id, StorageDescription description) { }

	public void Clear() { }

	public IReadOnlyDictionary<Int32, BuilderLootDescription> get_BuilderLootInventories() { }

	public IReadOnlyDictionary<Int32, CargoDescription> get_Cargos() { }

	public IReadOnlyDictionary<Int32, CarDescription> get_Cars() { }

	public IReadOnlyDictionary<Int32, CarTrunkDescription> get_CarTrunks() { }

	public IReadOnlyDictionary<Int32, GrenadeDescription> get_Grenades() { }

	public IReadOnlyDictionary<Int32, HelicopterDescription> get_Helicopters() { }

	public IReadOnlyDictionary<Int32, HelicopterTrunkDescription> get_HelicopterTrunks() { }

	public IReadOnlyDictionary<Int32, DefenseBlockDescription> get_PlotBuildingDefenseBlocks() { }

	public IReadOnlyDictionary<Int32, PlotContainerDescription> get_PlotContainerInventories() { }

	public IReadOnlyDictionary<Int32, ValueTuple`2<PlotSlotDescription, Int32>> get_PlotKinematicObjectsControllers() { }

	public IReadOnlyDictionary<Int32, PlotSlotDescription> get_Plots() { }

	public IReadOnlyDictionary<Int32, StorageDescription> get_StorageInventories() { }

	public void Remove(int id) { }

}

