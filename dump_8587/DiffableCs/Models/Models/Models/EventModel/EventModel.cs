namespace Models.Models.EventModel;

public class EventModel : IEventModel
{
	private bool _invoked; //Field offset: 0x10

	public override bool Invoked
	{
		 get { } //Length: 5
	}

	public EventModel() { }

	public override void Clear() { }

	public override bool get_Invoked() { }

	public override void Invoke() { }

}

