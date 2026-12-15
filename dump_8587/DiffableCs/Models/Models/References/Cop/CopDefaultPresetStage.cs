namespace Models.References.Cop;

[BinarySerializable]
public class CopDefaultPresetStage
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public CopPresetDescription preset; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal CopPresetDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly long <StartOffset>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<CopPresetDescription> <PresetFunc>k__BackingField; //Field offset: 0x18

	public CopPresetDescription Preset
	{
		 get { } //Length: 37
	}

	public Func<CopPresetDescription> PresetFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long StartOffset
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopDefaultPresetStage(long startOffset, Func<CopPresetDescription> presetFunc) { }

	public CopPresetDescription get_Preset() { }

	[CompilerGenerated]
	public Func<CopPresetDescription> get_PresetFunc() { }

	[CompilerGenerated]
	public long get_StartOffset() { }

	public static CopDefaultPresetStage New(long startOffset, CopPresetDescription preset) { }

}

