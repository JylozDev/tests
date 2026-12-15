namespace Models.References.DefenseBlock;

public static class RaidDefenseBlockSettingsDescription
{
	public const long InitialRaidLockTime = 420000; //Field offset: 0x0
	public const long AdditionalRaidLockTime = 180000; //Field offset: 0x0
	public const long RepairDefenseBlockTime = 7000; //Field offset: 0x0

	public static long CalculateRaidLockTime(long now, long raidLockTs) { }

	public static int GetDefenseBlockPublicModelEntityId(int defenseBlockPrivateModelEntityId) { }

}

