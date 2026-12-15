namespace Game.Battle.Window;

public class WindowModel
{
	private readonly HashSet<LocationBreakableColliderDescription> _brokenColliders; //Field offset: 0x10

	public bool IsBroken
	{
		 get { } //Length: 64
	}

	public WindowModel() { }

	public void AddBrokenCollider(LocationBreakableColliderDescription colliderDescription) { }

	public bool get_IsBroken() { }

	public void RemoveBrokenCollider(LocationBreakableColliderDescription colliderDescription) { }

}

