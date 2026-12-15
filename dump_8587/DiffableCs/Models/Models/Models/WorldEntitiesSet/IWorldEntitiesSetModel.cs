namespace Models.Models.WorldEntitiesSet;

public interface IWorldEntitiesSetModel : IEnumerable<Int32>, IEnumerable
{

	public bool Contains(int id) { }

}

