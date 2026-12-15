namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CryptoWorkbenchUpgradeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CryptoWorkbenchUpgradeItemTypeViewDescription")]
public class CryptoWorkbenchUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public CryptoWorkbenchUpgradeItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

