namespace Epic.OnlineServices.Platform;

public sealed class PlatformInterface : Handle
{
	public static readonly Utf8String CHECKFORLAUNCHERANDRESTART_ENV_VAR; //Field offset: 0x0
	public const int OPTIONS_SANDBOXID_MAX_LENGTH = 64; //Field offset: 0x0
	public const int OPTIONS_PRODUCTID_MAX_LENGTH = 64; //Field offset: 0x0
	public const int OPTIONS_ENCRYPTIONKEY_LENGTH = 64; //Field offset: 0x0
	public const int OPTIONS_DEPLOYMENTID_MAX_LENGTH = 64; //Field offset: 0x0
	public const int OPTIONS_API_LATEST = 15; //Field offset: 0x0
	public const int LOCALECODE_MAX_LENGTH = 9; //Field offset: 0x0
	public const int LOCALECODE_MAX_BUFFER_LEN = 10; //Field offset: 0x0
	public const int RTCOPTIONS_API_LATEST = 3; //Field offset: 0x0
	public const int INITIALIZE_THREADAFFINITY_API_LATEST = 4; //Field offset: 0x0
	public const int INITIALIZEOPTIONS_PRODUCTVERSION_MAX_LENGTH = 64; //Field offset: 0x0
	public const int INITIALIZEOPTIONS_PRODUCTNAME_MAX_LENGTH = 64; //Field offset: 0x0
	public const int GETDESKTOPCROSSPLAYSTATUS_API_LATEST = 1; //Field offset: 0x0
	public const int COUNTRYCODE_MAX_LENGTH = 4; //Field offset: 0x0
	public const int COUNTRYCODE_MAX_BUFFER_LEN = 5; //Field offset: 0x0
	public const int CLIENTCREDENTIALS_CLIENTSECRET_MAX_LENGTH = 64; //Field offset: 0x0
	public const int CLIENTCREDENTIALS_CLIENTID_MAX_LENGTH = 64; //Field offset: 0x0
	public const int INITIALIZE_API_LATEST = 5; //Field offset: 0x0
	public const int WINDOWS_RTCOPTIONS_API_LATEST = 1; //Field offset: 0x0

	private static PlatformInterface() { }

	public PlatformInterface() { }

	public PlatformInterface(IntPtr innerHandle) { }

	public Result CheckForLauncherAndRestart() { }

	public static PlatformInterface Create(ref WindowsOptions options) { }

	public static PlatformInterface Create(ref Options options) { }

	public AchievementsInterface GetAchievementsInterface() { }

	public Result GetActiveCountryCode(EpicAccountId localUserId, out Utf8String outBuffer) { }

	public Result GetActiveLocaleCode(EpicAccountId localUserId, out Utf8String outBuffer) { }

	public AntiCheatClientInterface GetAntiCheatClientInterface() { }

	public AntiCheatServerInterface GetAntiCheatServerInterface() { }

	public ApplicationStatus GetApplicationStatus() { }

	public AuthInterface GetAuthInterface() { }

	public ConnectInterface GetConnectInterface() { }

	public CustomInvitesInterface GetCustomInvitesInterface() { }

	public Result GetDesktopCrossplayStatus(ref GetDesktopCrossplayStatusOptions options, out DesktopCrossplayStatusInfo outDesktopCrossplayStatusInfo) { }

	public EcomInterface GetEcomInterface() { }

	public FriendsInterface GetFriendsInterface() { }

	public IntegratedPlatformInterface GetIntegratedPlatformInterface() { }

	public KWSInterface GetKWSInterface() { }

	public LeaderboardsInterface GetLeaderboardsInterface() { }

	public LobbyInterface GetLobbyInterface() { }

	public MetricsInterface GetMetricsInterface() { }

	public ModsInterface GetModsInterface() { }

	public NetworkStatus GetNetworkStatus() { }

	public Result GetOverrideCountryCode(out Utf8String outBuffer) { }

	public Result GetOverrideLocaleCode(out Utf8String outBuffer) { }

	public P2PInterface GetP2PInterface() { }

	public PlayerDataStorageInterface GetPlayerDataStorageInterface() { }

	public PresenceInterface GetPresenceInterface() { }

	public ProgressionSnapshotInterface GetProgressionSnapshotInterface() { }

	public ReportsInterface GetReportsInterface() { }

	public RTCAdminInterface GetRTCAdminInterface() { }

	public RTCInterface GetRTCInterface() { }

	public SanctionsInterface GetSanctionsInterface() { }

	public SessionsInterface GetSessionsInterface() { }

	public StatsInterface GetStatsInterface() { }

	public TitleStorageInterface GetTitleStorageInterface() { }

	public UIInterface GetUIInterface() { }

	public UserInfoInterface GetUserInfoInterface() { }

	public static Result Initialize(ref InitializeOptions options) { }

	public void Release() { }

	public Result SetApplicationStatus(ApplicationStatus newStatus) { }

	public Result SetNetworkStatus(NetworkStatus newStatus) { }

	public Result SetOverrideCountryCode(Utf8String newCountryCode) { }

	public Result SetOverrideLocaleCode(Utf8String newLocaleCode) { }

	public static Result Shutdown() { }

	public void Tick() { }

	public static Utf8String ToString(NetworkStatus networkStatus) { }

	public static Utf8String ToString(ApplicationStatus applicationStatus) { }

}

