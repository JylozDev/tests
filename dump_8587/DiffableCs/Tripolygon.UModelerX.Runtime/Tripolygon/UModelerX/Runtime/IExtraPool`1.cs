namespace Tripolygon.UModelerX.Runtime;

public interface IExtraPool
{

	public T Get(int id) { }

	public void UpdateElement(EdElemHeader header, T data) { }

}

