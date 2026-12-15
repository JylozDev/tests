namespace Game.Battle.EntityModel.CollectionTable;

public class CollectionTableTargetProvider : TargetProvider
{
	private readonly CollectionTableTargetActions _targetActions; //Field offset: 0x20

	public CollectionTableTargetProvider(CollectionTableTargetActions targetActions) { }

	protected virtual ITargetAction GetTargetAction() { }

}

