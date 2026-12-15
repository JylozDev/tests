namespace Models.Models.InteractableObjectOpened;

public class InteractableObjectOpenedModel
{
	private readonly IPrimitiveData<Boolean> _data; //Field offset: 0x10
	private readonly HashSet<Int32> _interactingCharacters; //Field offset: 0x18

	public bool IsOpened
	{
		 get { } //Length: 70
	}

	public InteractableObjectOpenedModel(IPrimitiveData<Boolean> data) { }

	public void AddInteractingCharacter(int entityId) { }

	public bool ContainsInteractingCharacter(int entityId) { }

	public bool get_IsOpened() { }

	public void RemoveInteractingCharacter(int entityId) { }

	private void UpdateOpenedState() { }

}

