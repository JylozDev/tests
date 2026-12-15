namespace Utils.MeshTransformationTool;

[IsReadOnly]
internal struct BorderVertexComparer : IComparer<BorderVertex>
{
	public static readonly BorderVertexComparer instance; //Field offset: 0x0

	private static BorderVertexComparer() { }

	public override int Compare(BorderVertex x, BorderVertex y) { }

}

