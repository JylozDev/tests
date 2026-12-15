namespace Models.Models.Intention;

public class IntentionModel
{
	private readonly IPrimitiveData<Boolean> _intention; //Field offset: 0x10

	public bool HasIntention
	{
		 get { } //Length: 70
	}

	public IntentionModel(IPrimitiveData<Boolean> intention) { }

	public void Clear() { }

	public bool get_HasIntention() { }

	public void Set() { }

}

