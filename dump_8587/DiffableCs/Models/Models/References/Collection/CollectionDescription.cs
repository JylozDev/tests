namespace Models.References.Collection;

[BinarySerializable]
public class CollectionDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CollectionRequiredItem>> <ItemListCollection>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CargoDescription> <RewardFunc>k__BackingField; //Field offset: 0x28

	public IReadOnlyList<CollectionRequiredItem> ItemList
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<CollectionRequiredItem>> ItemListCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoDescription Reward
	{
		 get { } //Length: 37
	}

	public Func<CargoDescription> RewardFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionDescription(string id, int index, Lazy<IReadOnlyList`1<CollectionRequiredItem>> itemListCollection, Func<CargoDescription> rewardFunc) { }

	public IReadOnlyList<CollectionRequiredItem> get_ItemList() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CollectionRequiredItem>> get_ItemListCollection() { }

	public CargoDescription get_Reward() { }

	[CompilerGenerated]
	public Func<CargoDescription> get_RewardFunc() { }

}

