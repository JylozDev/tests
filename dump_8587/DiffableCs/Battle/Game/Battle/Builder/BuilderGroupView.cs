namespace Game.Battle.Builder;

public class BuilderGroupView : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _title; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotView[] <Items>k__BackingField; //Field offset: 0x28

	public private BuilderSlotView[] Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BuilderGroupView() { }

	[CompilerGenerated]
	public BuilderSlotView[] get_Items() { }

	[CompilerGenerated]
	private void set_Items(BuilderSlotView[] value) { }

	public void SetTitle(LocalizedString text) { }

}

