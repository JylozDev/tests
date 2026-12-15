namespace Framework.Replication.EnumItem;

public abstract class EnumItem : Identified, IEnumItem, IIdentified
{
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x18

	public override int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[NullableContext(1)]
	protected EnumItem(string id, int index) { }

	[CompilerGenerated]
	public override int get_Index() { }

}

