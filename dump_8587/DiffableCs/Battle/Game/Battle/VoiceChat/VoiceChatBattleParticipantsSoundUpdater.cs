namespace Game.Battle.VoiceChat;

public class VoiceChatBattleParticipantsSoundUpdater : IUpdater
{
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly VoiceChatViewDescription _voiceChatViewDescription; //Field offset: 0x20
	private readonly PooledLoadedComponentContent<SoundEmitterView> _soundEmitterViewContent; //Field offset: 0x28
	private readonly Dictionary<ProductUserId, IDisposableContent`1<SoundEmitterView>> _participantSoundEmittersContent; //Field offset: 0x30
	private readonly HashSet<ProductUserId> _participantsToRemove; //Field offset: 0x38

	public VoiceChatBattleParticipantsSoundUpdater(BattleModel battleModel, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private void ClearParticipants() { }

	public override void Update() { }

	private void UpdateAudioInput(VoiceChatBattleParticipantModel battleParticipantModel, bool shouldPosting, SoundEmitterView soundEmitterView) { }

	private void UpdateEmitter(VoiceChatBattleParticipantModel battleParticipantModel, bool shouldPosting, out bool hasSoundEmitter, out SoundEmitterView soundEmitterView) { }

	private void UpdateParticipants() { }

	private void UpdateStates(VoiceChatBattleParticipantModel battleParticipantModel, bool shouldPosting) { }

}

