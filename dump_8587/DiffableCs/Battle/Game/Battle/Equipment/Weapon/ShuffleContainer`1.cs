namespace Game.Battle.Equipment.Weapon;

public class ShuffleContainer
{
	private List<T> _collection; //Field offset: 0x0
	private int _iterator; //Field offset: 0x0

	public ShuffleContainer`1(IEnumerable<T> collection) { }

	public ShuffleContainer`1() { }

	public T GetNext() { }

	public void SetCollection(IEnumerable<T> collection) { }

}

