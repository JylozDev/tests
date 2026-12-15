namespace Game.Global.VoiceChat;

public class VoiceChatViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private float _muteRadius; //Field offset: 0x18
	[SerializeField]
	private float _unmuteRadius; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private Event <BattleVoiceChatEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private State <DefaultState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private State <MuteAroundState>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private long <MinSpeakingTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <DefaultVolume>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private float <MuteSqrDistance>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private float <UnmuteSqrDistance>k__BackingField; //Field offset: 0x48

	public private Event BattleVoiceChatEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private State DefaultState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float DefaultVolume
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private long MinSpeakingTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private State MuteAroundState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float MuteSqrDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float UnmuteSqrDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public VoiceChatViewDescription() { }

	[CompilerGenerated]
	public Event get_BattleVoiceChatEvent() { }

	[CompilerGenerated]
	public State get_DefaultState() { }

	[CompilerGenerated]
	public float get_DefaultVolume() { }

	[CompilerGenerated]
	public long get_MinSpeakingTs() { }

	[CompilerGenerated]
	public State get_MuteAroundState() { }

	[CompilerGenerated]
	public float get_MuteSqrDistance() { }

	[CompilerGenerated]
	public float get_UnmuteSqrDistance() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BattleVoiceChatEvent(Event value) { }

	[CompilerGenerated]
	private void set_DefaultState(State value) { }

	[CompilerGenerated]
	private void set_DefaultVolume(float value) { }

	[CompilerGenerated]
	private void set_MinSpeakingTs(long value) { }

	[CompilerGenerated]
	private void set_MuteAroundState(State value) { }

	[CompilerGenerated]
	private void set_MuteSqrDistance(float value) { }

	[CompilerGenerated]
	private void set_UnmuteSqrDistance(float value) { }

}

