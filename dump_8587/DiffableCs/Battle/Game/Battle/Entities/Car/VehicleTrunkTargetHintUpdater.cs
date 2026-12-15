namespace Game.Battle.Entities.Car;

public class VehicleTrunkTargetHintUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public VehicleTrunkTargetHintUpdater <>4__this; //Field offset: 0x10
		public ITargetObject targetObject; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly TargetHintObjectsModel _targetHintModel; //Field offset: 0x10
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x18
	private readonly int _entityId; //Field offset: 0x20
	private readonly ITargetObject _targetObject; //Field offset: 0x28
	private bool _isVisible; //Field offset: 0x30

	public VehicleTrunkTargetHintUpdater(TargetHintObjectsModel targetHintModel, InventoryDialogModel inventoryDialogModel, int entityId, ITargetObject targetObject, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

