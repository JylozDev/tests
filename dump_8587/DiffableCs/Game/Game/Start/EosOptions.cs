namespace Game.Start;

public class EosOptions
{
	[SerializeField]
	public string ProductId; //Field offset: 0x10
	[SerializeField]
	public string SandboxId; //Field offset: 0x18
	[SerializeField]
	public string DeploymentId; //Field offset: 0x20
	[SerializeField]
	[Space]
	public bool HasAntiCheat; //Field offset: 0x28
	[SerializeField]
	public bool HasVoiceChat; //Field offset: 0x29
	[SerializeField]
	public bool IsLogsEnabled; //Field offset: 0x2A
	[SerializeField]
	[Tooltip("Без античита: защита устройства (TPM, Secure Boot и другие), которую видит клиент. С античитом флаги берутся из EOS")]
	public AntiCheatCommonClientSystemConfig FakeSystemConfig; //Field offset: 0x2C

	public EosOptions() { }

}

