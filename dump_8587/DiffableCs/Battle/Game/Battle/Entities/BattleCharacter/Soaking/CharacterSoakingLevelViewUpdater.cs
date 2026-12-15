namespace Game.Battle.Entities.BattleCharacter.Soaking;

public class CharacterSoakingLevelViewUpdater : LODUpdater
{
	private const float _bodyDecreaseSpeed = 0,07; //Field offset: 0x0
	private const float _headDecreaseSpeed = 0,25; //Field offset: 0x0
	private const float _visibleOnDistance = 20; //Field offset: 0x0
	private const float _visibleOnDistanceSqr = 400; //Field offset: 0x0
	private readonly CharacterCustomizationView _customizationView; //Field offset: 0x18
	private readonly SoakingBoundsView _soakingBoundsView; //Field offset: 0x20
	private readonly IMovementModel _characterPosition; //Field offset: 0x28
	private readonly Transform _camera; //Field offset: 0x30
	private readonly WorldWaterZonesClientModel _waterZonesModel; //Field offset: 0x38
	private readonly IBattleCharacterStateModel _state; //Field offset: 0x40
	private readonly CharacterWaterZonesModel _characterWaterZonesModel; //Field offset: 0x48
	private float _currentBodySoaking; //Field offset: 0x50
	private float _currentHeadSoaking; //Field offset: 0x54
	private BattleCharacterState _oldState; //Field offset: 0x58

	private bool HasJustRespawned
	{
		private get { } //Length: 91
	}

	public CharacterSoakingLevelViewUpdater(BattleCharacterEntityView view, Transform camera, IMovementModel characterPosition, BattleCharacterModel characterModel, BattleModel battleModel, IRegisterDisposable registerDisposable, CharacterWaterZonesModel characterWaterZonesModel) { }

	private bool get_HasJustRespawned() { }

	private ValueTuple<Single, Single> GetTargetSoakingLevel(Vector3 cameraPosition) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void MoveCurrentSoakingTowardsTarget(float targetBodySoaking, float targetHeadSoaking, ref float currentBodySoaking, ref float currentHeadSoaking) { }

}

