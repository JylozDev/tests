namespace Models.Models.Interact;

public class InteractModel
{
	private const int _empty = -1; //Field offset: 0x0
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x10

	public bool Contains
	{
		 get { } //Length: 77
	}

	public int EntityId
	{
		 get { } //Length: 70
	}

	public InteractModel(IPrimitiveData<Int32> entityId) { }

	public bool CheckInteract(int entityId) { }

	public bool get_Contains() { }

	public int get_EntityId() { }

	public void Set(int entityId) { }

	public void Unset() { }

}

