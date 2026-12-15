namespace Models.References.Collection;

public class ComputedCollectionConfig
{
	private readonly Dictionary<CargoDescription, CollectionDescription> _collectionByCargo; //Field offset: 0x10
	private readonly Dictionary<CollectionTableUpgradeSlotDescription, CollectionTableSlotDescription> _slotsByUpgrades; //Field offset: 0x18

	public IReadOnlyDictionary<CargoDescription, CollectionDescription> CollectionByCargo
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, CollectionTableSlotDescription> SlotsByUpgrades
	{
		 get { } //Length: 5
	}

	public ComputedCollectionConfig(References references) { }

	public IReadOnlyDictionary<CargoDescription, CollectionDescription> get_CollectionByCargo() { }

	public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, CollectionTableSlotDescription> get_SlotsByUpgrades() { }

}

