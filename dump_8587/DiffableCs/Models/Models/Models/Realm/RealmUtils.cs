namespace Models.Models.Realm;

public static class RealmUtils
{

	public static long CalculateRealmLifeTime(long now, long startTs) { }

	public static long CalculateRealmLifeTimeEndTs(long startTs, RealmVersion realmVersion) { }

	public static bool CheckRealmTypeRequirements(RealmTypeDescription realmType, int imprisonmentYears, int transactionsTotalUsd) { }

	public static long GetNextScheduleRealmStartTs(long now, RealmScheduleConfig config) { }

	public static RealmOccupancy GetOccupancy(int usersCount, int usersLimit, float lowOccupancyRatio, float mediumOccupancyRatio) { }

	public static long GetPreviousScheduleRealmStartTs(long now, RealmScheduleConfig config) { }

	public static RealmParams GetRealmParams(RealmVersion realmVersion) { }

	public static long GetTimeSinceWeekStart(long now) { }

	public static bool HasSchedule(RealmScheduleConfig config) { }

	public static bool IsRealmAvailableToJoin(long now, long startTs, int usersCount, RealmVersion realmVersion) { }

	public static bool IsRealmAvailableToJoin(long now, long startTs, int usersCount, long maxLifetime, int maxUsersCount) { }

	public static bool IsRealmLifetimeEnded(long now, long startTs, RealmVersion realmVersion) { }

	public static bool ValidateRealmLifetime(long now, long startTs, long maxLifetime) { }

	public static bool ValidateRealmUsersCount(int usersCount, int maxUsersCount) { }

}

