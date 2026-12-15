namespace Tripolygon.UModelerX.Runtime;

public class RiggingBoneTree
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public Transform searchTransform; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal bool <SearchBone>b__0(RiggingBone a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public string boneName; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <SearchBone>b__0(RiggingBone a) { }

	}

	internal class RiggingBone : INotifyPropertyChanged
	{
		[SerializeField]
		private bool isSelected; //Field offset: 0x10
		public Matrix4x4 matrix; //Field offset: 0x14
		public Transform transform; //Field offset: 0x58
		public int parentIndex; //Field offset: 0x60
		public List<Int32> childrenIndex; //Field offset: 0x68
		public int depth; //Field offset: 0x70
		[CompilerGenerated]
		private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x78

		public override event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			 add { } //Length: 158
			[CompilerGenerated]
			 remove { } //Length: 158
		}

		public bool IsSelected
		{
			 get { } //Length: 5
			 set { } //Length: 148
		}

		public bool IsTop
		{
			 get { } //Length: 8
		}

		public string name
		{
			 get { } //Length: 29
		}

		public Vector3 pos
		{
			 get { } //Length: 195
			 set { } //Length: 151
		}

		public Quaternion rotation
		{
			 get { } //Length: 190
			 set { } //Length: 142
		}

		public RiggingBone(Transform inTransform) { }

		[CompilerGenerated]
		public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

		public virtual bool Equals(object obj) { }

		public bool get_IsSelected() { }

		public bool get_IsTop() { }

		public string get_name() { }

		public Vector3 get_pos() { }

		public Quaternion get_rotation() { }

		public RiggingBone GetChildren(List<RiggingBone> riggingBones, int childIndex) { }

		public Vector3 GetEnd(RiggingBone prevBone) { }

		public Vector3 GetEnd() { }

		public virtual int GetHashCode() { }

		public RiggingBone GetParent(List<RiggingBone> riggingBones) { }

		public PathData GetPathData(List<RiggingBone> riggingBones) { }

		public float GetSize(List<RiggingBone> riggingBones, float defaultSize) { }

		private float GetSizeInternal(List<RiggingBone> riggingBones, float defaultSize, int depth) { }

		public Vector3 GetStart(List<RiggingBone> riggingBones) { }

		public bool IsRoot(List<RiggingBone> riggingBones) { }

		public static bool op_Equality(RiggingBone lhs, RiggingBone rhs) { }

		public static bool op_Inequality(RiggingBone lhs, RiggingBone rhs) { }

		[CompilerGenerated]
		public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

		public void set_IsSelected(bool value) { }

		public void set_pos(Vector3 value) { }

		public void set_rotation(Quaternion value) { }

	}

	[SerializeField]
	private List<RiggingBone> riggingBones; //Field offset: 0x10
	[SerializeField]
	private RiggingBone rootRiggingBone; //Field offset: 0x18
	[SerializeField]
	private RiggingBone[] selectedBones; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler TreeChanged; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler SelectionChanged; //Field offset: 0x30

	public event EventHandler SelectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler TreeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public List<RiggingBone> RiggingBones
	{
		 get { } //Length: 5
	}

	public RiggingBone RootRiggingBone
	{
		 get { } //Length: 5
	}

	public RiggingBone[] SelectedBones
	{
		 get { } //Length: 478
		 set { } //Length: 821
	}

	public RiggingBoneTree() { }

	[CompilerGenerated]
	public void add_SelectionChanged(EventHandler value) { }

	[CompilerGenerated]
	public void add_TreeChanged(EventHandler value) { }

	public void Backup(ref RiggingBoneBackup rootRiggingBoneBackup, ref List<RiggingBoneBackup>& riggingBoneBackupList) { }

	private static void Backup(List<RiggingBone> riggingBones, RiggingBone riggingBone, RiggingBoneBackup riggingBoneBackup) { }

	private RiggingBone BuildBones(Transform searchTransform, int inDepth) { }

	public void BuildBoneTree(Transform rootBone) { }

	public void Clear() { }

	public void Copy(Transform rootBone, RiggingBoneTree sourceBoneTree) { }

	public List<RiggingBone> get_RiggingBones() { }

	public RiggingBone get_RootRiggingBone() { }

	public RiggingBone[] get_SelectedBones() { }

	public bool IsValidate() { }

	[CompilerGenerated]
	public void remove_SelectionChanged(EventHandler value) { }

	[CompilerGenerated]
	public void remove_TreeChanged(EventHandler value) { }

	private static void Restore(RiggingBone riggingBone, RiggingBoneBackup riggingBoneBackup) { }

	public void Restore(RiggingBoneBackup rootRiggingBoneBackup, List<RiggingBoneBackup> riggingBoneBackupList) { }

	private void RiggingBone_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	public RiggingBone SearchBone(Transform searchTransform) { }

	public RiggingBone SearchBone(string boneName) { }

	public void set_SelectedBones(RiggingBone[] value) { }

}

