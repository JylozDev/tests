namespace Models.Models.EventModel;

public interface IEventModel
{

	public bool Invoked
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public bool get_Invoked() { }

	public void Invoke() { }

}

