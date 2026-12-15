namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderTargetHintUpdater : IStoppedUpdater
{
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x10
	private readonly ITargetObject _targetObject; //Field offset: 0x18
	private readonly BreakableColliderModel _breakableCollider; //Field offset: 0x20
	private bool _isVisible; //Field offset: 0x28

	public BreakableColliderTargetHintUpdater(TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject, BreakableColliderModel breakableCollider, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateVisible(bool isVisible) { }

}

