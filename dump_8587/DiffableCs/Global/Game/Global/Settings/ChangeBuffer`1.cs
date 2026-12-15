namespace Game.Global.Settings;

public class ChangeBuffer : IChangeBufferValue<T>, IChangeBuffer
{
	[CompilerGenerated]
	private Action<T> OnValueSet; //Field offset: 0x0
	private readonly Action<T> _apply; //Field offset: 0x0
	private T _temporaryValue; //Field offset: 0x0
	[CompilerGenerated]
	private T <CurrentValue>k__BackingField; //Field offset: 0x0

	public override event Action<T> OnValueSet
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public private override T CurrentValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override bool IsDirty
	{
		 get { } //Length: 82
	}

	public override T TemporaryValue
	{
		 get { } //Length: 5
		 set { } //Length: 28
	}

	public ChangeBuffer`1(Action<T> apply, T currentValue) { }

	[CompilerGenerated]
	public override void add_OnValueSet(Action<T> value) { }

	public override void Apply() { }

	public override void Discard() { }

	[CompilerGenerated]
	public override T get_CurrentValue() { }

	public override bool get_IsDirty() { }

	public override T get_TemporaryValue() { }

	[CompilerGenerated]
	public override void remove_OnValueSet(Action<T> value) { }

	[CompilerGenerated]
	private void set_CurrentValue(T value) { }

	public override void set_TemporaryValue(T value) { }

	public override void SetTemporaryValueWithoutNotify(T value) { }

}

