namespace Tripolygon.UModelerX.Runtime;

public sealed class MaterialCollection : CustomCollection<Material>
{
	private int highlightIndex; //Field offset: 0x58

	public int HighlightIndex
	{
		 get { } //Length: 4
		 set { } //Length: 236
	}

	internal MaterialCollection(IList<Material> materialList) { }

	public int get_HighlightIndex() { }

	internal void Refresh() { }

	public void set_HighlightIndex(int value) { }

}

