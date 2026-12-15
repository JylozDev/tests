namespace Game.Global.SkinCenter.Customization.Models;

public class SkinLoadingModel : ISkinLoadingModel<T>, ISkinLoadingModel
{
	[CompilerGenerated]
	private Task <LoadingTask>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <LoadingVersion>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private SkinLoadingState <State>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private CustomizationAwaitingMode <Mode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private T <CurrentValue>k__BackingField; //Field offset: 0x0

	public override T CurrentValue
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public override bool IsLoaded
	{
		 get { } //Length: 8
	}

	public override bool IsLoading
	{
		 get { } //Length: 8
	}

	public override Task LoadingTask
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override int LoadingVersion
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override CustomizationAwaitingMode Mode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override SkinLoadingState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SkinLoadingModel`1() { }

	[CompilerGenerated]
	public override T get_CurrentValue() { }

	public override bool get_IsLoaded() { }

	public override bool get_IsLoading() { }

	[CompilerGenerated]
	public override Task get_LoadingTask() { }

	[CompilerGenerated]
	public override int get_LoadingVersion() { }

	[CompilerGenerated]
	public override CustomizationAwaitingMode get_Mode() { }

	[CompilerGenerated]
	public override SkinLoadingState get_State() { }

	[CompilerGenerated]
	public void set_CurrentValue(T value) { }

	[CompilerGenerated]
	public override void set_LoadingTask(Task value) { }

	[CompilerGenerated]
	public override void set_LoadingVersion(int value) { }

	[CompilerGenerated]
	public override void set_Mode(CustomizationAwaitingMode value) { }

	[CompilerGenerated]
	public override void set_State(SkinLoadingState value) { }

}

