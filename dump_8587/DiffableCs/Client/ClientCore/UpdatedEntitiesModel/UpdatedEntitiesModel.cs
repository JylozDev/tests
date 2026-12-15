namespace ClientCore.UpdatedEntitiesModel;

public class UpdatedEntitiesModel : IUpdatedEntitiesModel
{
	private readonly HashSet<Int32> _added; //Field offset: 0x10
	private readonly HashSet<Int32> _removed; //Field offset: 0x18

	public override HashSet<Int32> Added
	{
		 get { } //Length: 5
	}

	public override HashSet<Int32> Removed
	{
		 get { } //Length: 5
	}

	public UpdatedEntitiesModel() { }

	public override void Add(int id) { }

	public override void Clear() { }

	public override HashSet<Int32> get_Added() { }

	public override HashSet<Int32> get_Removed() { }

	public override void Remove(int id) { }

}

