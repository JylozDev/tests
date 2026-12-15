namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityTargetHintUpdater : IStoppedUpdater
{
	private readonly ITargetObject _targetObject; //Field offset: 0x10
	private readonly AccessEntityModel _accessEntityModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x28
	private readonly ComputedLocationDescription _location; //Field offset: 0x30
	private readonly Dictionary<Int32, StaticLootObjectModel> _staticLootObjects; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x40

	public AccessEntityTargetHintUpdater(ITargetObject targetObject, AccessEntityModel accessEntityModel, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateVisible(bool isVisible) { }

}

