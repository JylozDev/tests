namespace Game.Battle.EntityModel.PointOfInterest;

public class PointOfInterestTargetHintVisibleUpdater : IStoppedUpdater
{
	private readonly ITargetObject _targetObject; //Field offset: 0x10
	private readonly PointOfInterestEntityModel _entityModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x28
	private bool _shouldBeAdded; //Field offset: 0x30

	public PointOfInterestTargetHintVisibleUpdater(BattleModel battleModel, ITargetObject targetObject, PointOfInterestEntityModel entityModel, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateVisible(bool shouldBeAdded) { }

}

