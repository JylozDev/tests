namespace Tripolygon.UModelerX.Runtime;

public class UModelerXHotspotMesh
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<HotspotLayout> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Build>b__6_0(HotspotLayout a) { }

	}

	[SerializeField]
	private EdMesh edMesh; //Field offset: 0x10
	private EditorMeshes editorMeshes; //Field offset: 0x18

	public EditorMeshes EditorMeshes
	{
		 get { } //Length: 5
	}

	public UModelerXHotspotMesh() { }

	public void Build(UModelerXHotspot hotspotLayout) { }

	public EditorMeshes get_EditorMeshes() { }

	public void InitOverlay() { }

	public void Render(Matrix4x4 tm, Rect viewPort, EdElemSelection edElemSelection) { }

	public void UpdateSelection() { }

}

