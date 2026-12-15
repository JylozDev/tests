namespace Models.Utils.Collections.EventsSet;

public interface IEventsSet
{

	public int Count
	{
		 get { } //Length: 0
	}

	public int Add() { }

	public void Clear() { }

	public int get_Count() { }

	public T GetEvent(int index) { }

}

