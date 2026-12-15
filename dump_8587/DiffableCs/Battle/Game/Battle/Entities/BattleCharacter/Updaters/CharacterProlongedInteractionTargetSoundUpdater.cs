namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterProlongedInteractionTargetSoundUpdater : LODUpdater
{
	private struct SoundData
	{
		public SoundSource Source; //Field offset: 0x0
		public Event Start; //Field offset: 0x8
		public Event Interrupted; //Field offset: 0x10
		public Transform TargetTransform; //Field offset: 0x18
		public Switch SoundSwitch; //Field offset: 0x20
		public bool StopOnInterrupt; //Field offset: 0x28

	}

	private enum SoundSource : int
	{
		None = 0,
		Target = 1,
		Character = 2,
	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x20
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x38
	private readonly GameObject _characterSoundEmitter; //Field offset: 0x40
	private readonly Event _takeLootSound; //Field offset: 0x48
	private int _entityId; //Field offset: 0x50
	private long _endTs; //Field offset: 0x58
	private SoundData _activeSound; //Field offset: 0x60

	public CharacterProlongedInteractionTargetSoundUpdater(IBattleEntitiesModel battleEntitiesModel, ProlongedInteractionModel prolongedInteractionModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, SoundEmitter soundEmitter, GameObject characterSoundEmitter, Event takeLootSound, IRegisterDisposable registerDisposable) { }

	private void HandleStartAction(int entityId) { }

	private void HandleStopAction() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private SoundData ResolveLootObject(ILootObjectModel lootObjectModel) { }

	private SoundData ResolvePointOfInterest(PointOfInterestEntityModel pointOfInterest) { }

	private bool TryResolveTarget(int entityId, out SoundData result) { }

}

