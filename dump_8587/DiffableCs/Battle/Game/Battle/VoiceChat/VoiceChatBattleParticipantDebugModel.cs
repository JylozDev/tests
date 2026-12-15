namespace Game.Battle.VoiceChat;

public class VoiceChatBattleParticipantDebugModel
{
	public float Timer; //Field offset: 0x10
	public int PreviousWriteCount; //Field offset: 0x14
	public int WriteCount; //Field offset: 0x18
	public int PreviousReadCount; //Field offset: 0x1C
	public int ReadCount; //Field offset: 0x20
	public int MinFillPercent; //Field offset: 0x24
	public int MaxFillPercent; //Field offset: 0x28
	public bool IsFormatChanged; //Field offset: 0x2C
	public int FormatChangeCount; //Field offset: 0x30

	public VoiceChatBattleParticipantDebugModel() { }

}

