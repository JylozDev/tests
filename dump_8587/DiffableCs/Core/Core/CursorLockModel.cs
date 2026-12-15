namespace Core;

public class CursorLockModel
{
	private readonly SortedList<CursorLockKey, CursorLockMode> _locks; //Field offset: 0x10

	public CursorLockMode Value
	{
		 get { } //Length: 278
	}

	public CursorLockModel() { }

	public void Add(CursorLockKey key, CursorLockMode mode) { }

	public CursorLockMode get_Value() { }

	public void Remove(CursorLockKey key) { }

}

