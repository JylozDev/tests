namespace Epic.OnlineServices.Achievements;

public sealed class AchievementsInterface : Handle
{
	public const int ACHIEVEMENT_UNLOCKTIME_UNDEFINED = -1; //Field offset: 0x0
	public const int STATTHRESHOLD_API_LATEST = 1; //Field offset: 0x0
	public const int STATTHRESHOLDS_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYPLAYERACHIEVEMENTS_API_LATEST = 2; //Field offset: 0x0
	public const int QUERYDEFINITIONS_API_LATEST = 3; //Field offset: 0x0
	public const int PLAYERSTATINFO_API_LATEST = 1; //Field offset: 0x0
	public const int PLAYERACHIEVEMENT_API_LATEST = 2; //Field offset: 0x0
	public const int GETUNLOCKEDACHIEVEMENTCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETPLAYERACHIEVEMENTCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETACHIEVEMENTDEFINITIONCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int DEFINITION_API_LATEST = 1; //Field offset: 0x0
	public const int DEFINITIONV2_API_LATEST = 2; //Field offset: 0x0
	public const int COPYUNLOCKEDACHIEVEMENTBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYUNLOCKEDACHIEVEMENTBYACHIEVEMENTID_API_LATEST = 1; //Field offset: 0x0
	public const int COPYPLAYERACHIEVEMENTBYINDEX_API_LATEST = 2; //Field offset: 0x0
	public const int COPYPLAYERACHIEVEMENTBYACHIEVEMENTID_API_LATEST = 2; //Field offset: 0x0
	public const int COPYDEFINITIONV2BYINDEX_API_LATEST = 2; //Field offset: 0x0
	public const int COPYDEFINITIONV2BYACHIEVEMENTID_API_LATEST = 2; //Field offset: 0x0
	public const int COPYDEFINITIONBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYDEFINITIONBYACHIEVEMENTID_API_LATEST = 1; //Field offset: 0x0
	public const int COPYACHIEVEMENTDEFINITIONV2BYINDEX_API_LATEST = 2; //Field offset: 0x0
	public const int COPYACHIEVEMENTDEFINITIONV2BYACHIEVEMENTID_API_LATEST = 2; //Field offset: 0x0
	public const int ADDNOTIFYACHIEVEMENTSUNLOCKED_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYACHIEVEMENTSUNLOCKEDV2_API_LATEST = 2; //Field offset: 0x0
	public const int UNLOCKACHIEVEMENTS_API_LATEST = 1; //Field offset: 0x0
	public const int UNLOCKEDACHIEVEMENT_API_LATEST = 1; //Field offset: 0x0

	public AchievementsInterface() { }

	public AchievementsInterface(IntPtr innerHandle) { }

	public ulong AddNotifyAchievementsUnlocked(ref AddNotifyAchievementsUnlockedOptions options, object clientData, OnAchievementsUnlockedCallback notificationFn) { }

	public ulong AddNotifyAchievementsUnlockedV2(ref AddNotifyAchievementsUnlockedV2Options options, object clientData, OnAchievementsUnlockedCallbackV2 notificationFn) { }

	public Result CopyAchievementDefinitionByAchievementId(ref CopyAchievementDefinitionByAchievementIdOptions options, out Nullable<Definition>& outDefinition) { }

	public Result CopyAchievementDefinitionByIndex(ref CopyAchievementDefinitionByIndexOptions options, out Nullable<Definition>& outDefinition) { }

	public Result CopyAchievementDefinitionV2ByAchievementId(ref CopyAchievementDefinitionV2ByAchievementIdOptions options, out Nullable<DefinitionV2>& outDefinition) { }

	public Result CopyAchievementDefinitionV2ByIndex(ref CopyAchievementDefinitionV2ByIndexOptions options, out Nullable<DefinitionV2>& outDefinition) { }

	public Result CopyPlayerAchievementByAchievementId(ref CopyPlayerAchievementByAchievementIdOptions options, out Nullable<PlayerAchievement>& outAchievement) { }

	public Result CopyPlayerAchievementByIndex(ref CopyPlayerAchievementByIndexOptions options, out Nullable<PlayerAchievement>& outAchievement) { }

	public Result CopyUnlockedAchievementByAchievementId(ref CopyUnlockedAchievementByAchievementIdOptions options, out Nullable<UnlockedAchievement>& outAchievement) { }

	public Result CopyUnlockedAchievementByIndex(ref CopyUnlockedAchievementByIndexOptions options, out Nullable<UnlockedAchievement>& outAchievement) { }

	public uint GetAchievementDefinitionCount(ref GetAchievementDefinitionCountOptions options) { }

	public uint GetPlayerAchievementCount(ref GetPlayerAchievementCountOptions options) { }

	public uint GetUnlockedAchievementCount(ref GetUnlockedAchievementCountOptions options) { }

	public void QueryDefinitions(ref QueryDefinitionsOptions options, object clientData, OnQueryDefinitionsCompleteCallback completionDelegate) { }

	public void QueryPlayerAchievements(ref QueryPlayerAchievementsOptions options, object clientData, OnQueryPlayerAchievementsCompleteCallback completionDelegate) { }

	public void RemoveNotifyAchievementsUnlocked(ulong inId) { }

	public void UnlockAchievements(ref UnlockAchievementsOptions options, object clientData, OnUnlockAchievementsCompleteCallback completionDelegate) { }

}

