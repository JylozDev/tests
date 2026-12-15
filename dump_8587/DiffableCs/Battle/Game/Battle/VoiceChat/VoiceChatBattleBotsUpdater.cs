namespace Game.Battle.VoiceChat;

public class VoiceChatBattleBotsUpdater : IUpdater
{
	private const int _sampleRate = 48000; //Field offset: 0x0
	private const int _maxSamplesPerFrame = 4096; //Field offset: 0x0
	private const float _amplitude = 0,3; //Field offset: 0x0
	private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x20
	private readonly Dictionary<String, VoiceChatBattleBotModel> _bots; //Field offset: 0x28
	private readonly List<String> _idsToRemove; //Field offset: 0x30
	private readonly Int16[] _samples; //Field offset: 0x38
	private float _samplesRemainder; //Field offset: 0x40

	public VoiceChatBattleBotsUpdater(BattleModel battleModel) { }

	private bool IsDead(BattleCharacterSlotModel slotModel) { }

	public override void Update() { }

	private void UpdateParticipants() { }

	private void WriteAudio() { }

}

