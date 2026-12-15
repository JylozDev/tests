namespace Tripolygon.UModelerX.Runtime;

public interface ICommandTransaction
{

	public bool IsModified
	{
		 get { } //Length: 0
	}

	public void Commit() { }

	public bool get_IsModified() { }

	public void Rollback() { }

}

