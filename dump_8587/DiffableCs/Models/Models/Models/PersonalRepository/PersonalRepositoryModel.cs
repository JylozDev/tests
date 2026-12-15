namespace Models.Models.PersonalRepository;

public class PersonalRepositoryModel
{
	private readonly DynamicLinesCountInventoryModel _inventoryModel; //Field offset: 0x10

	public IInventoryModel InventoryModel
	{
		 get { } //Length: 5
	}

	public PersonalRepositoryModel(PersonalRepositoryData data) { }

	public IInventoryModel get_InventoryModel() { }

	public void RefreshLineCount(long now, VipModel vipModel) { }

}

