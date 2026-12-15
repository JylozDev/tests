namespace Models.Models.RealmInfoSource;

[Flags]
public enum RealmInfoSource : byte
{
	None = 0,
	SettlementPopulation = 1,
	OwnedSettlements = 2,
	ClanConquestSectors = 4,
	ClanConquestObjects = 8,
	ChatMessages = 16,
	LastCreatedRealms = 32,
}

