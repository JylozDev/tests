namespace ClientCore.UpdatedEntitiesModel;

public interface IUpdatedEntitiesModel
{

	public HashSet<Int32> Added
	{
		 get { } //Length: 0
	}

	public HashSet<Int32> Removed
	{
		 get { } //Length: 0
	}

	public void Add(int id) { }

	public void Clear() { }

	public HashSet<Int32> get_Added() { }

	public HashSet<Int32> get_Removed() { }

	public void Remove(int id) { }

}

