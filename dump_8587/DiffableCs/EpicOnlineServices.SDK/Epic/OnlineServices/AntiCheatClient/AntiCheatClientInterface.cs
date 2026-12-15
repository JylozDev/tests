namespace Epic.OnlineServices.AntiCheatClient;

public sealed class AntiCheatClientInterface : Handle
{
	public const int ADDEXTERNALINTEGRITYCATALOG_API_LATEST = 1; //Field offset: 0x0
	public const int SETPERSISTENTSETTING_API_LATEST = 1; //Field offset: 0x0
	public const int RESERVED02_API_LATEST = 1; //Field offset: 0x0
	public const int REGISTERPEER_MIN_AUTHENTICATIONTIMEOUT = 40; //Field offset: 0x0
	public const int REGISTERPEER_MAX_AUTHENTICATIONTIMEOUT = 120; //Field offset: 0x0
	public const int REGISTERPEER_API_LATEST = 3; //Field offset: 0x0
	public const int RECEIVEMESSAGEFROMSERVER_API_LATEST = 1; //Field offset: 0x0
	public const int RECEIVEMESSAGEFROMPEER_API_LATEST = 1; //Field offset: 0x0
	public const int PROTECTMESSAGE_API_LATEST = 1; //Field offset: 0x0
	public const int POLLSTATUS_API_LATEST = 1; //Field offset: 0x0
	public const int PERSISTENTSETTING_MAX_VALUE_LENGTH = 256; //Field offset: 0x0
	public static readonly IntPtr PEER_SELF; //Field offset: 0x0
	public const int ONMESSAGETOSERVERCALLBACK_MAX_MESSAGE_SIZE = 512; //Field offset: 0x0
	public const int ONMESSAGETOPEERCALLBACK_MAX_MESSAGE_SIZE = 512; //Field offset: 0x0
	public const int GETSYSTEMREQUIREMENTSTATUS_API_LATEST = 1; //Field offset: 0x0
	public const int GETSYSTEMCONFIG_API_LATEST = 1; //Field offset: 0x0
	public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1; //Field offset: 0x0
	public const int GETPERSISTENTSETTING_API_LATEST = 1; //Field offset: 0x0
	public const int GETMODULEBUILDID_API_LATEST = 1; //Field offset: 0x0
	public const int ENDSESSION_API_LATEST = 1; //Field offset: 0x0
	public const int BEGINSESSION_API_LATEST = 3; //Field offset: 0x0
	public const int ADDNOTIFYPEERAUTHSTATUSCHANGED_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYPEERACTIONREQUIRED_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYMESSAGETOSERVER_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYMESSAGETOPEER_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYCLIENTINTEGRITYVIOLATED_API_LATEST = 1; //Field offset: 0x0
	public const int UNPROTECTMESSAGE_API_LATEST = 1; //Field offset: 0x0
	public const int UNREGISTERPEER_API_LATEST = 1; //Field offset: 0x0

	private static AntiCheatClientInterface() { }

	public AntiCheatClientInterface() { }

	public AntiCheatClientInterface(IntPtr innerHandle) { }

	public Result AddExternalIntegrityCatalog(ref AddExternalIntegrityCatalogOptions options) { }

	public ulong AddNotifyClientIntegrityViolated(ref AddNotifyClientIntegrityViolatedOptions options, object clientData, OnClientIntegrityViolatedCallback notificationFn) { }

	public ulong AddNotifyMessageToPeer(ref AddNotifyMessageToPeerOptions options, object clientData, OnMessageToPeerCallback notificationFn) { }

	public ulong AddNotifyMessageToServer(ref AddNotifyMessageToServerOptions options, object clientData, OnMessageToServerCallback notificationFn) { }

	public ulong AddNotifyPeerActionRequired(ref AddNotifyPeerActionRequiredOptions options, object clientData, OnPeerActionRequiredCallback notificationFn) { }

	public ulong AddNotifyPeerAuthStatusChanged(ref AddNotifyPeerAuthStatusChangedOptions options, object clientData, OnPeerAuthStatusChangedCallback notificationFn) { }

	public Result BeginSession(ref BeginSessionOptions options) { }

	public Result EndSession(ref EndSessionOptions options) { }

	public Result GetModuleBuildId(ref GetModuleBuildIdOptions options, out uint outModuleBuildId) { }

	public Result GetPersistentSetting(ref GetPersistentSettingOptions options, out PersistentSettingValue outValue, out Utf8String outValueStringBuffer) { }

	public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes) { }

	public Result GetSystemConfig(ref GetSystemConfigOptions options, out AntiCheatCommonClientSystemConfig outSystemConfig) { }

	public Result GetSystemRequirementStatus(ref GetSystemRequirementStatusOptions options, out AntiCheatClientSystemRequirementStatus outRequirementStatus, out Utf8String outReason) { }

	public Result PollStatus(ref PollStatusOptions options, out AntiCheatClientViolationType outViolationType, out Utf8String outMessage) { }

	public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<Byte> outBuffer, out uint outBytesWritten) { }

	public Result ReceiveMessageFromPeer(ref ReceiveMessageFromPeerOptions options) { }

	public Result ReceiveMessageFromServer(ref ReceiveMessageFromServerOptions options) { }

	public Result RegisterPeer(ref RegisterPeerOptions options) { }

	public void RemoveNotifyClientIntegrityViolated(ulong notificationId) { }

	public void RemoveNotifyMessageToPeer(ulong notificationId) { }

	public void RemoveNotifyMessageToServer(ulong notificationId) { }

	public void RemoveNotifyPeerActionRequired(ulong notificationId) { }

	public void RemoveNotifyPeerAuthStatusChanged(ulong notificationId) { }

	public Result Reserved02(ref Reserved02Options options) { }

	public Result SetPersistentSetting(ref SetPersistentSettingOptions options) { }

	public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<Byte> outBuffer, out uint outBytesWritten) { }

	public Result UnregisterPeer(ref UnregisterPeerOptions options) { }

}

