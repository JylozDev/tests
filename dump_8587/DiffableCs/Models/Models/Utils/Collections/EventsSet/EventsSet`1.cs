namespace Models.Utils.Collections.EventsSet;

public class EventsSet : IEventsSet<T>
{
	private T[] _data; //Field offset: 0x0
	private int _count; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 4
	}

	public EventsSet`1(int capacity = 8) { }

	public override int Add() { }

	public override void Clear() { }

	public override int get_Count() { }

	public override T GetEvent(int index) { }

}

