namespace Game.Global.EpicOnlineServices;

public class EosAntiCheatModel
{
	public readonly Queue<Byte[]> ServerToClientMessages; //Field offset: 0x10
	public bool BeginSessionRequest; //Field offset: 0x18
	public bool SessionActive; //Field offset: 0x19
	public string SecurityViolationDetails; //Field offset: 0x20

	public EosAntiCheatModel() { }

}

