namespace Game.Battle.EntityModel.Player;

public class InVehicleCharacterVisibleUpdater : IUpdater
{
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x10
	private readonly CharacterInVehiclesModel _charactersInVehiclesModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly float _characterInVehicleVisibleDistanceSqr; //Field offset: 0x28
	private readonly float _characterInVehicleUnVisibleDistanceSqr; //Field offset: 0x2C
	private readonly RaycastHit[] _resultsBuffer; //Field offset: 0x30
	private readonly int _layerMask; //Field offset: 0x38

	public InVehicleCharacterVisibleUpdater(BattleModel battleModel, CharacterRoleViewDescriptions characterRoleViewDescriptions) { }

	private Vector3 GetPlayerPos() { }

	private bool IsRaycastVehicleCharacter(Vector3 from, Vector3 to, Vector3 playerPosition) { }

	private bool IsVehicleCharacterVisible(int vehicleId, int characterId, Vector3 playerPosition) { }

	public override void Update() { }

}

