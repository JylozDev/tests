namespace Epic.OnlineServices.AntiCheatServer;

public sealed class AntiCheatServerInterface : Handle
{
	public const int ADDNOTIFYCLIENTACTIONREQUIRED_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYCLIENTAUTHSTATUSCHANGED_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYMESSAGETOCLIENT_API_LATEST = 1; //Field offset: 0x0
	public const int BEGINSESSION_API_LATEST = 3; //Field offset: 0x0
	public const int BEGINSESSION_MAX_REGISTERTIMEOUT = 120; //Field offset: 0x0
	public const int BEGINSESSION_MIN_REGISTERTIMEOUT = 10; //Field offset: 0x0
	public const int ENDSESSION_API_LATEST = 1; //Field offset: 0x0
	public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1; //Field offset: 0x0
	public const int ONMESSAGETOCLIENTCALLBACK_MAX_MESSAGE_SIZE = 512; //Field offset: 0x0
	public const int PROTECTMESSAGE_API_LATEST = 1; //Field offset: 0x0
	public const int RECEIVEMESSAGEFROMCLIENT_API_LATEST = 1; //Field offset: 0x0
	public const int REGISTERCLIENT_API_LATEST = 4; //Field offset: 0x0
	public const int SETCLIENTNETWORKSTATE_API_LATEST = 1; //Field offset: 0x0
	public const int UNPROTECTMESSAGE_API_LATEST = 1; //Field offset: 0x0
	public const int UNREGISTERCLIENT_API_LATEST = 1; //Field offset: 0x0

	public AntiCheatServerInterface() { }

	public AntiCheatServerInterface(IntPtr innerHandle) { }

	public ulong AddNotifyClientActionRequired(ref AddNotifyClientActionRequiredOptions options, object clientData, OnClientActionRequiredCallback notificationFn) { }

	public ulong AddNotifyClientAuthStatusChanged(ref AddNotifyClientAuthStatusChangedOptions options, object clientData, OnClientAuthStatusChangedCallback notificationFn) { }

	public ulong AddNotifyMessageToClient(ref AddNotifyMessageToClientOptions options, object clientData, OnMessageToClientCallback notificationFn) { }

	public Result BeginSession(ref BeginSessionOptions options) { }

	public Result EndSession(ref EndSessionOptions options) { }

	public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes) { }

	public Result LogEvent(ref LogEventOptions options) { }

	public Result LogGameRoundEnd(ref LogGameRoundEndOptions options) { }

	public Result LogGameRoundStart(ref LogGameRoundStartOptions options) { }

	public Result LogPlayerDespawn(ref LogPlayerDespawnOptions options) { }

	public Result LogPlayerRevive(ref LogPlayerReviveOptions options) { }

	public Result LogPlayerSpawn(ref LogPlayerSpawnOptions options) { }

	public Result LogPlayerTakeDamage(ref LogPlayerTakeDamageOptions options) { }

	public Result LogPlayerTick(ref LogPlayerTickOptions options) { }

	public Result LogPlayerUseAbility(ref LogPlayerUseAbilityOptions options) { }

	public Result LogPlayerUseWeapon(ref LogPlayerUseWeaponOptions options) { }

	public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<Byte> outBuffer, out uint outBytesWritten) { }

	public Result ReceiveMessageFromClient(ref ReceiveMessageFromClientOptions options) { }

	public Result RegisterClient(ref RegisterClientOptions options) { }

	public Result RegisterEvent(ref RegisterEventOptions options) { }

	public void RemoveNotifyClientActionRequired(ulong notificationId) { }

	public void RemoveNotifyClientAuthStatusChanged(ulong notificationId) { }

	public void RemoveNotifyMessageToClient(ulong notificationId) { }

	public Result SetClientDetails(ref SetClientDetailsOptions options) { }

	public Result SetClientNetworkState(ref SetClientNetworkStateOptions options) { }

	public Result SetGameSessionId(ref SetGameSessionIdOptions options) { }

	public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<Byte> outBuffer, out uint outBytesWritten) { }

	public Result UnregisterClient(ref UnregisterClientOptions options) { }

}

