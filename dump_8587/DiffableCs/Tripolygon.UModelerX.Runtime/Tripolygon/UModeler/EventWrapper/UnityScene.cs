namespace Tripolygon.UModeler.EventWrapper;

public class UnityScene
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Scene, Int32> <>9__4_0; //Field offset: 0x8
		public static Func<Scene, Int32> <>9__4_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <GetSceneHandleIndex>b__4_0(Scene sc) { }

		internal int <GetSceneHandleIndex>b__4_1(Scene sc) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public FieldInfo intField; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal int <GetSceneHandleIndex>b__2(Scene sc) { }

	}

	private static Func<Scene, Int32> getHandleIntFunc; //Field offset: 0x0
	private static PropertyInfo handleProp; //Field offset: 0x8
	private static MethodInfo implicitIntOp; //Field offset: 0x10

	public UnityScene() { }

	public static int GetSceneHandleIndex(Scene scene) { }

	public static int GetSceneHandleIndex(Nullable<Scene> scene) { }

}

