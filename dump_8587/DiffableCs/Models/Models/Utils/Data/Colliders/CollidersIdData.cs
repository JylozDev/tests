namespace Models.Utils.Data.Colliders;

[DefaultMember("Item")]
public class CollidersIdData
{
	internal struct CollidersIdDataBodyEnumerator
	{
		private readonly CollidersIdData _data; //Field offset: 0x0
		private int _arrayIndex; //Field offset: 0x8
		private int _index; //Field offset: 0xC

		public PhysicsBodyId Current
		{
			 get { } //Length: 199
		}

		internal CollidersIdDataBodyEnumerator(CollidersIdData data) { }

		public PhysicsBodyId get_Current() { }

		public bool MoveNext() { }

	}

	public int BoxesCount; //Field offset: 0x10
	public PhysicsBodyId[] Boxes; //Field offset: 0x18
	public int TrianglesCount; //Field offset: 0x20
	public PhysicsBodyId[] Triangles; //Field offset: 0x28
	public int CapsulesCount; //Field offset: 0x30
	public PhysicsBodyId[] Capsules; //Field offset: 0x38
	public int HullsCount; //Field offset: 0x40
	public PhysicsBodyId[] Hulls; //Field offset: 0x48
	public int HullDataCount; //Field offset: 0x50
	public Int32[] HullData; //Field offset: 0x58

	public PhysicsBodyId Item
	{
		 get { } //Length: 167
	}

	public CollidersIdData() { }

	public PhysicsBodyId get_Item(int index) { }

	public CollidersIdDataBodyEnumerator GetEnumerator() { }

}

