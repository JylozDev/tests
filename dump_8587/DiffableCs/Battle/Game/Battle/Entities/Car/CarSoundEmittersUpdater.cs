namespace Game.Battle.Entities.Car;

public class CarSoundEmittersUpdater : LODUpdater
{
	private readonly CarClientModel _carClientModel; //Field offset: 0x18
	private readonly CarViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly GameObject[] _soundEmitters; //Field offset: 0x28
	private Nullable<Boolean> _isCarOnGround; //Field offset: 0x30
	private Nullable<Int32> _roundSpeed; //Field offset: 0x34

	public CarSoundEmittersUpdater(CarClientModel carClientModel, CarViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable, GameObject[] soundEmitters) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateOnGround() { }

	private void UpdateRoundSpeed() { }

}

