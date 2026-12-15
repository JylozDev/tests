namespace Game.Battle.VoiceChat;

public class VoiceChatBattleBotModel
{
	[CompilerGenerated]
	private readonly VoiceChatBattleParticipantModel <Participant>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <Frequency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private double <Phase>k__BackingField; //Field offset: 0x20

	public float Frequency
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public VoiceChatBattleParticipantModel Participant
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public double Phase
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public VoiceChatBattleBotModel(VoiceChatBattleParticipantModel participant, float frequency) { }

	[CompilerGenerated]
	public float get_Frequency() { }

	[CompilerGenerated]
	public VoiceChatBattleParticipantModel get_Participant() { }

	[CompilerGenerated]
	public double get_Phase() { }

	[CompilerGenerated]
	public void set_Phase(double value) { }

}

