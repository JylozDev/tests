namespace CommunityToolkit.HighPerformance.Helpers;

[NullableContext(1)]
public interface IInAction
{

	public void Invoke(in T item) { }

}

