namespace Game.Battle.Entities.Player.Vehicle.Updaters;

public class CharacterInVehicleAnimationUpdater : IUpdater
{
	private class MissingVehicleReport
	{
		private const long _timeout = 10000; //Field offset: 0x0
		private readonly BattleCharacterModel _characterModel; //Field offset: 0x10
		private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
		private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
		private readonly InVehicleModel _inVehicleModel; //Field offset: 0x28
		private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
		private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
		private readonly TimeModel _time; //Field offset: 0x40
		private readonly long _createdTs; //Field offset: 0x48
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"key", "value"})]
		private List<ValueTuple`2<String, Object>> _report; //Field offset: 0x50
		private int _vehicleEntityId; //Field offset: 0x58
		private long _startTs; //Field offset: 0x60

		public MissingVehicleReport(BattleCharacterModel characterModel, BattleCharacterModel serverModel, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

		[CompilerGenerated]
		private void <.ctor>b__12_0() { }

		private void Finish(string outcome) { }

		private float GetPlayerDistance() { }

		private long GetServerTs() { }

		private bool IsPlayer() { }

		private bool IsVehicleFound() { }

		public void Start(BattleCharacterState fromState) { }

		public void Update() { }

	}

	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x28
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x30
	private readonly MissingVehicleReport _missingVehicleReport; //Field offset: 0x38
	private BattleCharacterState _state; //Field offset: 0x40
	private readonly ICharacterInVehicleAnimationModel _inCarAnimationModel; //Field offset: 0x48
	private readonly ICharacterInVehicleAnimationModel _inHelicopterAnimationModel; //Field offset: 0x50
	private ICharacterInVehicleAnimationModel _vehicleAnimation; //Field offset: 0x58

	public CharacterInVehicleAnimationUpdater(CharacterAnimationView animationView, IBattleCharacterStateModel stateModel, InVehicleModel inVehicleModel, WorldEntitiesModel worldEntitiesModel, BattleScreenContent content, INow now, BattleCharacterModel characterModel, BattleCharacterModel serverModel, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	private ICharacterInVehicleAnimationModel GetVehicleAnimationModel() { }

	private bool NeedAnimationForVehicleEnter() { }

	public override void Update() { }

}

