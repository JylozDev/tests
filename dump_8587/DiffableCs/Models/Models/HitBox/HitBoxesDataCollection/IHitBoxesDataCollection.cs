namespace Models.HitBox.HitBoxesDataCollection;

public interface IHitBoxesDataCollection : IEnumerable<HitBoxesData>, IEnumerable
{

	public HitBoxesData Get(long tickIndex) { }

}

