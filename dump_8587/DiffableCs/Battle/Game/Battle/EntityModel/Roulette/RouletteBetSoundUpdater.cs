namespace Game.Battle.EntityModel.Roulette;

public class RouletteBetSoundUpdater : IUpdater
{
	private readonly RouletteEntityModel _entityModel; //Field offset: 0x10
	private readonly RouletteView _view; //Field offset: 0x18
	private readonly Event _applyBetSound; //Field offset: 0x20
	private readonly Event _revokeBetSound; //Field offset: 0x28
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"betDescription", "count"})]
	private readonly Dictionary<Int32, ValueTuple`2<RouletteBetDescription, Int32>> _revokedBets; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"betDescription", "characterId"})]
	private Dictionary<ValueTuple`2<RouletteBetDescription, Int32>, Int32> _betSums; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"betDescription", "characterId"})]
	private Dictionary<ValueTuple`2<RouletteBetDescription, Int32>, Int32> _wasBetSums; //Field offset: 0x48
	private long _lastUpdateTickIndex; //Field offset: 0x50
	private RoulettePhaseDescription _wasPhase; //Field offset: 0x58

	public RouletteBetSoundUpdater(RouletteEntityModel entityModel, RouletteView view, Event applyBetSound, Event revokeBetSound, SoundEmitter soundEmitter) { }

	private void AddRevokedBet(int characterId, RouletteBetDescription betDescription) { }

	private void CalculateBetSums(Dictionary<ValueTuple`2<RouletteBetDescription, Int32>, Int32> betSums) { }

	private void PlayChangedBetSounds() { }

	public override void Update() { }

}

