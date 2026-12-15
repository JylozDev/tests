namespace Models.Models.CharacterImmuneState;

public class CharacterImmuneStateModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10

	public long EndTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 127
	}

	public CharacterImmuneStateModel(IPrimitiveData<Int64> endTs) { }

	public void Clear() { }

	public long get_EndTs() { }

	public bool get_IsActive() { }

	public void Set(long endTs) { }

}

