namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "VideoCardItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/VideoCardItemTypeViewDescription")]
public class VideoCardItemTypeViewDescription : InventoryItemTypeViewDescription
{

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public VideoCardItemTypeViewDescription() { }

	public virtual InventoryItemType get_Type() { }

}

