namespace Game.Battle.Entities.Building.Updaters;

public class LootTargetHintObjectUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x20
	private ILootObjectModel _lootObjectModel; //Field offset: 0x28
	private ITargetObject _targetObject; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38
	private ComputedLocationDescription _location; //Field offset: 0x40
	private Dictionary<Int32, AccessEntityModel> _accessEntities; //Field offset: 0x48
	private LocationAccessEntityDescription _accessEntityDescription; //Field offset: 0x50
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x58

	public LootTargetHintObjectUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	private bool GetIsVisible() { }

	public LootTargetHintObjectUpdater Init(ITargetObject targetObject, BattleModel battleModel, ILootObjectModel lootObjectModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

