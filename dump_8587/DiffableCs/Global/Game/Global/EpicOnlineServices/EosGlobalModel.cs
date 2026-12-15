namespace Game.Global.EpicOnlineServices;

public class EosGlobalModel
{
	public readonly bool HasAntiCheat; //Field offset: 0x10
	public readonly bool HasVoiceChat; //Field offset: 0x11
	[CompilerGenerated]
	private bool <IsServerServiceUnavailable>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private AntiCheatCommonClientSystemConfig <SystemConfig>k__BackingField; //Field offset: 0x14
	public readonly EosUserToken UserToken; //Field offset: 0x18
	public readonly EosPlatformInterfaces PlatformInterfaces; //Field offset: 0x20
	public readonly EosAntiCheatModel AntiCheatModel; //Field offset: 0x28

	public bool HasAnyFeature
	{
		 get { } //Length: 13
	}

	public bool IsServerServiceUnavailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsVoiceChatAvailable
	{
		 get { } //Length: 17
	}

	public AntiCheatCommonClientSystemConfig SystemConfig
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public EosGlobalModel(bool hasAntiCheat, bool hasVoiceChat, AntiCheatCommonClientSystemConfig systemConfig) { }

	public bool get_HasAnyFeature() { }

	[CompilerGenerated]
	public bool get_IsServerServiceUnavailable() { }

	public bool get_IsVoiceChatAvailable() { }

	[CompilerGenerated]
	public AntiCheatCommonClientSystemConfig get_SystemConfig() { }

	[CompilerGenerated]
	public void set_IsServerServiceUnavailable(bool value) { }

	[CompilerGenerated]
	public void set_SystemConfig(AntiCheatCommonClientSystemConfig value) { }

}

