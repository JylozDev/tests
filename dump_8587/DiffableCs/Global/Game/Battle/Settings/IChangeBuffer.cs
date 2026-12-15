namespace Game.Battle.Settings;

public interface IChangeBuffer
{

	public bool IsDirty
	{
		 get { } //Length: 0
	}

	public void Apply() { }

	public void Discard() { }

	public bool get_IsDirty() { }

}

