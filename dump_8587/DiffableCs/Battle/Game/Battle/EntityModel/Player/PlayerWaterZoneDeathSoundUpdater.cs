namespace Game.Battle.EntityModel.Player;

public class PlayerWaterZoneDeathSoundUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private readonly CharacterDeathModel _deathModel; //Field offset: 0x30
	private BattleCharacterState _state; //Field offset: 0x38

	public PlayerWaterZoneDeathSoundUpdater(BattleModel battleModel, IBattleCharacterStateModel stateModel, GameObject soundEmitter, Event soundEvent, CharacterDeathModel deathModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	public override void Update() { }

}

