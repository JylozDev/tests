namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CargoProductionWorkbenchUpgradeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CargoProductionWorkbenchUpgradeItemTypeViewDescription")]
public class CargoProductionWorkbenchUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription, ISerializationCallbackReceiver
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public CargoProductionWorkbenchUpgradeItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

