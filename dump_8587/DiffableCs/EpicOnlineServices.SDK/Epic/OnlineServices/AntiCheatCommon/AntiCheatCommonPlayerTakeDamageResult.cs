namespace Epic.OnlineServices.AntiCheatCommon;

public enum AntiCheatCommonPlayerTakeDamageResult : int
{
	None = 0,
	DownedDeprecated = 1,
	EliminatedDeprecated = 2,
	NormalToDowned = 3,
	NormalToEliminated = 4,
	DownedToEliminated = 5,
}

