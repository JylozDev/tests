namespace Common.ReactCore;

public interface IReactiveList : IEnumerable<T>, IEnumerable
{

	public ITrigger<T> Added
	{
		 get { } //Length: 0
	}

	public ITrigger<T> Removed
	{
		 get { } //Length: 0
	}

	public ITrigger<T> get_Added() { }

	public ITrigger<T> get_Removed() { }

}

