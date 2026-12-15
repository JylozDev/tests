namespace Game.Battle.EntityModel.Roulette;

public class RouletteWheelViewUpdater : IUpdater
{
	private readonly RouletteModel _model; //Field offset: 0x10
	private readonly RouletteWheelView _view; //Field offset: 0x18
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x20
	private readonly Dictionary<String, Event> _sounds; //Field offset: 0x28
	private RoulettePhaseDescription _lastPhase; //Field offset: 0x30
	private readonly long _phaseSumDuration; //Field offset: 0x38

	public RouletteWheelViewUpdater(RouletteModel model, RouletteWheelView view, RouletteWheelSoundEnumViewDescriptions soundViewDescriptions, SoundEmitter soundEmitter, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private void OnSoundEventPosted(string eventKey) { }

	public override void Update() { }

}

