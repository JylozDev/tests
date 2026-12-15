namespace Models.Models.MarkModel;

public interface IMarkModel
{

	public MarkDescription Description
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public long Ts
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public MarkDescription get_Description() { }

	public bool get_IsActive() { }

	public long get_Ts() { }

}

