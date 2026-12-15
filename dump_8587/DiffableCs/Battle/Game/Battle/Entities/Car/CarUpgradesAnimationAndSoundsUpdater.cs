namespace Game.Battle.Entities.Car;

public class CarUpgradesAnimationAndSoundsUpdater : IUpdater
{
	private readonly VehicleEntityView _vehicleEntityEntityEditor; //Field offset: 0x10
	private readonly int _vehicleId; //Field offset: 0x18
	private readonly CarEntityModel _carModel; //Field offset: 0x20
	private readonly PlotCarModel _plotCarModel; //Field offset: 0x28
	private readonly bool _isPlot; //Field offset: 0x30
	private readonly GameObject _viewSoundEmitter; //Field offset: 0x38
	private readonly Event _carHoodEvent; //Field offset: 0x40
	private readonly Switch _hoodOpenedSwitch; //Field offset: 0x48
	private readonly Switch _hoodClosedSwitch; //Field offset: 0x50
	private bool _isOpen; //Field offset: 0x58
	private bool _waitingWhileHoodClosed; //Field offset: 0x59

	public CarUpgradesAnimationAndSoundsUpdater(VehicleEntityView vehicleEntityEntityEditor, int vehicleId, CarEntityModel carModel, PlotCarModel plotCarModel, bool isPlot, GameObject viewSoundEmitter, Event carHoodEvent, Switch hoodOpenedSwitch, Switch hoodClosedSwitch) { }

	private bool IsHoodOpened(int id) { }

	public override void Update() { }

}

