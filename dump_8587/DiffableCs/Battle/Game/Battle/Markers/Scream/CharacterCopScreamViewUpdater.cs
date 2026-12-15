namespace Game.Battle.Markers.Scream;

public class CharacterCopScreamViewUpdater : LODUpdater
{
	private readonly MarkersModel _markersModel; //Field offset: 0x18
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x20
	private readonly BattleCharacterModel _characterServerModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private readonly BattleCharacterEntityView _characterView; //Field offset: 0x40
	private readonly CopSurrenderViewDescription _surrenderViewDescription; //Field offset: 0x48
	private readonly ScreamMarkerModel _screamMarkerModel; //Field offset: 0x50
	private readonly DefaultMarkerModel _attentionMarkerModel; //Field offset: 0x58
	private bool _isActive; //Field offset: 0x60

	public CharacterCopScreamViewUpdater(BattleModel battleModel, BattleCharacterModel characterServerModel, IBattleEntitiesModel battleEntitiesModel, INow now, BattleCharacterEntityView characterView, BattleScreenContent screenContent, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

