namespace Game.Battle.EntityModel.Plot;

public class LocationPlotSpotView
{
	internal class Original : IDisposable
	{
		[CompilerGenerated]
		private readonly Mesh[] <Meshes>k__BackingField; //Field offset: 0x10
		private readonly LocationPlotSpotView _parent; //Field offset: 0x18

		public Mesh[] Meshes
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public Original(LocationPlotSpotView parent) { }

		public override void Dispose() { }

		[CompilerGenerated]
		public Mesh[] get_Meshes() { }

		public void Reset() { }

	}

	[SerializeField]
	public Transform PlotSpot; //Field offset: 0x10
	[SerializeField]
	public MeshFilter[] MeshFilters; //Field offset: 0x18
	[SerializeField]
	public MeshCollider MeshCollider; //Field offset: 0x20
	private Original _original; //Field offset: 0x28

	public LocationPlotSpotView() { }

	public void Clear() { }

	public Original GetOriginalMeshes() { }

	public void Reset() { }

}

