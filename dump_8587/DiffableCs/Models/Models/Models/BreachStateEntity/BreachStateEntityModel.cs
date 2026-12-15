namespace Models.Models.BreachStateEntity;

public class BreachStateEntityModel
{
	private readonly BreachEntityData _data; //Field offset: 0x10

	public long EndTs
	{
		 get { } //Length: 61
	}

	public bool IsActive
	{
		 get { } //Length: 117
	}

	public BreachStateEntityModel(BreachEntityData data) { }

	public void Clear() { }

	public long get_EndTs() { }

	public bool get_IsActive() { }

	public void Start(long endTs) { }

}

