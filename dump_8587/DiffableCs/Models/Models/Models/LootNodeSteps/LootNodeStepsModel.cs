namespace Models.Models.LootNodeSteps;

public class LootNodeStepsModel
{
	private readonly IPrimitiveData<Int32> _stepsData; //Field offset: 0x10
	private readonly LocationLootNodeDescription _description; //Field offset: 0x18
	private int _totalSteps; //Field offset: 0x20

	public bool IsEmpty
	{
		 get { } //Length: 76
	}

	public int Steps
	{
		 get { } //Length: 70
	}

	public int TotalSteps
	{
		 get { } //Length: 4
	}

	public LootNodeStepsModel(IPrimitiveData<Int32> stepsData, LocationLootNodeDescription description) { }

	public bool get_IsEmpty() { }

	public int get_Steps() { }

	public int get_TotalSteps() { }

	public void Reset(Random random) { }

	public void Take() { }

}

