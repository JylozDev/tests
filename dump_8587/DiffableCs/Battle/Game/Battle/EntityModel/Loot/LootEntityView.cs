namespace Game.Battle.EntityModel.Loot;

public class LootEntityView : MonoBehaviour
{
	internal class LodLootEntityView
	{
		[CompilerGenerated]
		[SerializeField]
		private MeshFilter <MeshFilter>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private MeshRenderer <MeshRenderer>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private int <LodId>k__BackingField; //Field offset: 0x20

		public private int LodId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private MeshFilter MeshFilter
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private MeshRenderer MeshRenderer
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public LodLootEntityView() { }

		[CompilerGenerated]
		public int get_LodId() { }

		[CompilerGenerated]
		public MeshFilter get_MeshFilter() { }

		[CompilerGenerated]
		public MeshRenderer get_MeshRenderer() { }

		[CompilerGenerated]
		private void set_LodId(int value) { }

		[CompilerGenerated]
		private void set_MeshFilter(MeshFilter value) { }

		[CompilerGenerated]
		private void set_MeshRenderer(MeshRenderer value) { }

	}

	[SerializeField]
	public Transform MarkerRoot; //Field offset: 0x20
	[SerializeField]
	public TargetObjectView TargetObjectView; //Field offset: 0x28
	[SerializeField]
	public Collider Collider; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LodLootEntityView[] <Lods>k__BackingField; //Field offset: 0x38

	public private LodLootEntityView[] Lods
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LootEntityView() { }

	[CompilerGenerated]
	private LodLootEntityView[] get_Lods() { }

	[CompilerGenerated]
	public void set_Lods(LodLootEntityView[] value) { }

	public void SetCustomize(CharacterBagViewDescription viewDescription) { }

	public void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }

}

