namespace Game.Battle.Builder;

public class GroupsOrderList : ISerializationCallbackReceiver
{
	[SerializeField]
	private List<String> _list; //Field offset: 0x10
	[CompilerGenerated]
	private List<String> <List>k__BackingField; //Field offset: 0x18

	public private List<String> List
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GroupsOrderList() { }

	[CompilerGenerated]
	public List<String> get_List() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_List(List<String> value) { }

	public void UpdateGroups(HashSet<String> needGroupsOrder) { }

}

