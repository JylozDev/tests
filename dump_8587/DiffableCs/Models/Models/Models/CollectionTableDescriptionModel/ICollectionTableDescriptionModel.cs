namespace Models.Models.CollectionTableDescriptionModel;

public interface ICollectionTableDescriptionModel
{

	public CollectionTableDescription Description
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public CollectionTableDescription get_Description() { }

	public bool get_IsActive() { }

	public void Set(bool isActive, CollectionTableDescription description) { }

}

