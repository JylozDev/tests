namespace Tripolygon.UModelerX.Runtime;

public interface IArray
{

	public void Fill(T[] array, T value) { }

	public void Fill(T[] array, T value, int startIndex, int count) { }

}

