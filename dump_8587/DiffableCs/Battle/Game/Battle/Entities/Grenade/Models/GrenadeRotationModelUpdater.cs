namespace Game.Battle.Entities.Grenade.Models;

public class GrenadeRotationModelUpdater : UpdaterPoolItem, IUpdater
{
	private IReadOnlyDictionary<Int32, BattleCharacterEntityView> _characterViews; //Field offset: 0x20
	private GrenadeDataInterpolationModel _grenadeDataInterpolation; //Field offset: 0x28
	private GrenadeCollisionPointModel _grenadeCollisionPoint; //Field offset: 0x30
	private GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x38
	private GrenadeRotationModel _grenadeRotation; //Field offset: 0x40
	private GrenadeDrawTsModel _grenadeDrawTs; //Field offset: 0x48
	private GrenadeOwnerModel _grenadeOwner; //Field offset: 0x50
	private ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x58
	private bool _isStarted; //Field offset: 0x60

	public GrenadeRotationModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private Vector3 GetNotParallelAuxiliaryVector(in Vector3 original) { }

	private Vector3 GetRandomOrthogonalVector(in Vector3 source) { }

	public GrenadeRotationModelUpdater Init(GrenadeModel server, GrenadeClientModel client, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterViews, GrenadeViewDescriptions grenadeViewDescriptions, ICharacterSlotsModel characterSlotsModel) { }

	protected virtual void OnUpdate() { }

}

