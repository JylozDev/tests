namespace Models.References.Inventory;

[BinarySerializable]
public enum RarityItem : int
{
	NoRare = 0,
	Common = 1,
	Uncommon = 2,
	Rare = 3,
	Epic = 4,
	Legendary = 5,
	Exotic = 6,
}

