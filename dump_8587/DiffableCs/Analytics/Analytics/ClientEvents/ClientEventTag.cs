namespace Analytics.ClientEvents;

[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Analytics.ClientEvents.ClientEventTag>))]
public enum ClientEventTag : int
{
	ReputationScreen = 0,
	CustomizationScreen = 1,
	Season = 2,
	Packs = 3,
	Character = 4,
	Vehicle = 5,
	Weapon = 6,
	Bcoin = 7,
	Supplies = 8,
	Settlement = 9,
	Party = 10,
	Clan = 11,
	Mail = 12,
	Codex = 13,
	Settings = 14,
	Social = 15,
	RoadMap = 16,
	LeaveRealm = 17,
}

