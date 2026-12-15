namespace Game.Global.SkinCenter.Scene;

public class SkinCenterSceneUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SkinCenterCryptoCoinsViewDescription, IEnumerable`1<ILoadedContent>> <>9__2_1; //Field offset: 0x8
		public static Func<Boolean> <>9__2_4; //Field offset: 0x10
		public static Func<Boolean> <>9__2_5; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<ILoadedContent> <.ctor>b__2_1(SkinCenterCryptoCoinsViewDescription viewDescription) { }

		internal bool <.ctor>b__2_4() { }

		internal bool <.ctor>b__2_5() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public SkinCenterDialogModel dialogModel; //Field offset: 0x10
		public GlobalScreenContent globalScreenContent; //Field offset: 0x18
		public SkinCenterSceneView skinCenterView; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal IEnumerable<ILoadedContent> <.ctor>b__12(string id) { }

		internal IEnumerable<ILoadedContent> <.ctor>b__14(string id) { }

		internal IEnumerable<ILoadedContent> <.ctor>b__16(ValueTuple<String, Int32> id) { }

		internal IDitheringView <.ctor>b__18() { }

		internal IDitheringView <.ctor>b__19() { }

		internal ICustomizationCharacterView <.ctor>b__20() { }

		internal ICustomizationCharacterView <.ctor>b__21() { }

		internal IEnumerable<ILoadedContent> <.ctor>b__3(bool _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public SkinCenterSceneModel skinCenterSceneModel; //Field offset: 0x10
		public <>c__DisplayClass2_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass2_1() { }

		internal SkinCenterCryptoCoinsViewDescription <.ctor>b__0() { }

		internal SkinCenterCameraType <.ctor>b__10() { }

		internal SkinCenterCameraType <.ctor>b__17() { }

		internal bool <.ctor>b__2() { }

		internal SkinCenterCameraType <.ctor>b__22() { }

		internal SkinCenterCameraType <.ctor>b__6() { }

		internal SkinCenterCameraType <.ctor>b__7() { }

		internal SkinCenterCameraType <.ctor>b__8() { }

		internal void <.ctor>b__9() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_2
	{
		public string lastCarSkinId; //Field offset: 0x10
		public CarSlotDescription lastCarSlot; //Field offset: 0x18
		public <>c__DisplayClass2_1 CS$<>8__locals2; //Field offset: 0x20

		public <>c__DisplayClass2_2() { }

		internal string <.ctor>b__11() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_3
	{
		public string lastHelicopterSkinId; //Field offset: 0x10
		public HelicopterSlotDescription lastHelicopterSlot; //Field offset: 0x18
		public <>c__DisplayClass2_1 CS$<>8__locals3; //Field offset: 0x20

		public <>c__DisplayClass2_3() { }

		internal string <.ctor>b__13() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_4
	{
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Id", "Index"})]
		public ValueTuple<String, Int32> noneWeapon; //Field offset: 0x10
		public ValueTuple<String, Int32> lastNonPreviewWeapon; //Field offset: 0x20
		public <>c__DisplayClass2_1 CS$<>8__locals4; //Field offset: 0x30

		public <>c__DisplayClass2_4() { }

		internal ValueTuple<String, Int32> <.ctor>b__15() { }

	}

	private readonly List<IUpdater> _modelUpdaters; //Field offset: 0x10
	private readonly List<IUpdater> _updaters; //Field offset: 0x18

	public SkinCenterSceneUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView skinCenterView, GameObject soundEmitter, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, GlobalModel globalModel) { }

	public override void Update() { }

}

