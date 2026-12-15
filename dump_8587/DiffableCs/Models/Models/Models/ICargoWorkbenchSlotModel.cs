namespace Models.Models;

public interface ICargoWorkbenchSlotModel
{

	public long EndTs
	{
		 get { } //Length: 0
	}

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public long get_EndTs() { }

	public bool get_IsEmpty() { }

	public bool InProcess(long time) { }

}

