namespace UMX3rdParty.UnityMeshSimplifier;

public struct SimplificationOptions
{
	public static readonly SimplificationOptions Default; //Field offset: 0x0
	[Tooltip("If the border edges should be preserved.")]
	public bool PreserveBorderEdges; //Field offset: 0x0
	[Tooltip("If the UV seam edges should be preserved.")]
	public bool PreserveUVSeamEdges; //Field offset: 0x1
	[Tooltip("If the UV foldover edges should be preserved.")]
	public bool PreserveUVFoldoverEdges; //Field offset: 0x2
	[Tooltip("If the discrete curvature of the mesh surface be taken into account during simplification. Taking surface curvature into account can result in very good quality mesh simplification, but it can slow the simplification process significantly.")]
	public bool PreserveSurfaceCurvature; //Field offset: 0x3
	[Tooltip("If a feature for smarter vertex linking should be enabled, reducing artifacts at the cost of slower simplification.")]
	public bool EnableSmartLink; //Field offset: 0x4
	[Tooltip("The maximum distance between two vertices in order to link them.")]
	public double VertexLinkDistance; //Field offset: 0x8
	[Tooltip("The maximum iteration count. Higher number is more expensive but can bring you closer to your target quality.")]
	public int MaxIterationCount; //Field offset: 0x10
	[Tooltip("The agressiveness of the mesh simplification. Higher number equals higher quality, but more expensive to run.")]
	public double Agressiveness; //Field offset: 0x18
	[Tooltip("If a manual UV component count should be used (set by UV Component Count below), instead of the automatic detection.")]
	public bool ManualUVComponentCount; //Field offset: 0x20
	[Range(0, 4)]
	[Tooltip("The UV component count. The same UV component count will be used on all UV channels.")]
	public int UVComponentCount; //Field offset: 0x24
	[Range(90, 179)]
	[Tooltip("Border vertex preservation angle threshold (degrees). Angles larger than this are considered straight and can be collapsed.")]
	public float BorderEdgeAngleThreshold; //Field offset: 0x28

	private static SimplificationOptions() { }

}

