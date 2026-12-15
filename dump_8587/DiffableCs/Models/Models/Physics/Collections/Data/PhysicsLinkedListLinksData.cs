namespace Models.Physics.Collections.Data;

public class PhysicsLinkedListLinksData
{
	public int Root; //Field offset: 0x10
	public int FreeNodes; //Field offset: 0x14
	public Int32[] Prev; //Field offset: 0x18
	public Int32[] Next; //Field offset: 0x20
	public int Count; //Field offset: 0x28

	public PhysicsLinkedListLinksData() { }

}

