namespace CommunityToolkit.HighPerformance.Helpers;

[NullableContext(1)]
public interface IRefAction
{

	public void Invoke(ref T item) { }

}

