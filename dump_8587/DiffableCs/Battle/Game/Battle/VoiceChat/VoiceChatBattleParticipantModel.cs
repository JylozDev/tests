namespace Game.Battle.VoiceChat;

public class VoiceChatBattleParticipantModel : VoiceChatRoomParticipantModel
{
	[CompilerGenerated]
	private BattleCharacterSlotDescription <SlotDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Vector3> <Position>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Nullable<Vector3> <SoundEmitterPosition>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsPostingAudio>k__BackingField; //Field offset: 0x60

	public bool IsPostingAudio
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<Vector3> Position
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BattleCharacterSlotDescription SlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Vector3> SoundEmitterPosition
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public VoiceChatBattleParticipantModel(ProductUserId productUserId) { }

	[CompilerGenerated]
	public bool get_IsPostingAudio() { }

	[CompilerGenerated]
	public Nullable<Vector3> get_Position() { }

	[CompilerGenerated]
	public BattleCharacterSlotDescription get_SlotDescription() { }

	[CompilerGenerated]
	public Nullable<Vector3> get_SoundEmitterPosition() { }

	[CompilerGenerated]
	public void set_IsPostingAudio(bool value) { }

	[CompilerGenerated]
	public void set_Position(Nullable<Vector3> value) { }

	[CompilerGenerated]
	public void set_SlotDescription(BattleCharacterSlotDescription value) { }

	[CompilerGenerated]
	public void set_SoundEmitterPosition(Nullable<Vector3> value) { }

}

