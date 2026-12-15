namespace Game.Realm.Sectors;

public class RealmDottedLineView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private int <Sector1>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private int <Sector2>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <DotsRenderer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <SpacesRenderer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Material <UnselectedMaterial>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Material <SelectedMaterial>k__BackingField; //Field offset: 0x40
	private Material _unselectedMaterial; //Field offset: 0x48
	private Material _selectedMaterial; //Field offset: 0x50
	private Nullable<Boolean> _isSelected; //Field offset: 0x58

	public private MeshRenderer DotsRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int Sector1
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int Sector2
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Material SelectedMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer SpacesRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Material UnselectedMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmDottedLineView() { }

	[CompilerGenerated]
	public MeshRenderer get_DotsRenderer() { }

	[CompilerGenerated]
	public int get_Sector1() { }

	[CompilerGenerated]
	public int get_Sector2() { }

	[CompilerGenerated]
	public Material get_SelectedMaterial() { }

	[CompilerGenerated]
	public MeshRenderer get_SpacesRenderer() { }

	[CompilerGenerated]
	public Material get_UnselectedMaterial() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void set_DotsRenderer(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_Sector1(int value) { }

	[CompilerGenerated]
	private void set_Sector2(int value) { }

	[CompilerGenerated]
	private void set_SelectedMaterial(Material value) { }

	[CompilerGenerated]
	private void set_SpacesRenderer(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_UnselectedMaterial(Material value) { }

	public void UpdateSector(float outlineWidth, Color outlineColor, bool selected) { }

}

