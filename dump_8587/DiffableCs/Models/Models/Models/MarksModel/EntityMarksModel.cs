namespace Models.Models.MarksModel;

public class EntityMarksModel
{
	private readonly Dictionary<MarkDescription, EntityMarkModel> _marks; //Field offset: 0x10
	private int _index; //Field offset: 0x18

	public ValueCollection<MarkDescription, EntityMarkModel> Marks
	{
		 get { } //Length: 68
	}

	public EntityMarksModel(MarksData<EntityMarkData> data) { }

	public void Add(int entityId, long ts) { }

	public ValueCollection<MarkDescription, EntityMarkModel> get_Marks() { }

}

