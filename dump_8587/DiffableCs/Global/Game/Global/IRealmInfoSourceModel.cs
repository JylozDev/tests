namespace Game.Global;

public interface IRealmInfoSourceModel
{

	public RealmInfoSource Sources
	{
		 get { } //Length: 0
	}

	public RealmInfoSource get_Sources() { }

	public bool IsChanged(RealmInfoSource source) { }

	public bool IsReady(RealmInfoSource source) { }

}

