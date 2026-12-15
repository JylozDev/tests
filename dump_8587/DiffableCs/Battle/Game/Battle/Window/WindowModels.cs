namespace Game.Battle.Window;

[DefaultMember("Item")]
public class WindowModels
{
	private readonly List<WindowModel> _models; //Field offset: 0x10

	public WindowModel Item
	{
		 get { } //Length: 81
	}

	public WindowModels(int count) { }

	public WindowModel get_Item(int index) { }

	public void SetBrokenCollider(LocationBreakableColliderDescription colliderDescription) { }

	public void SetUnbrokenCollider(LocationBreakableColliderDescription colliderDescription) { }

}

