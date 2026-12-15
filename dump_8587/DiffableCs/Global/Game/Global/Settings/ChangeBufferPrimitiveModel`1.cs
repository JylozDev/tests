namespace Game.Global.Settings;

public class ChangeBufferPrimitiveModel : IChangeBufferValue<T>, IChangeBuffer
{
	[CompilerGenerated]
	private Action<T> OnValueSet; //Field offset: 0x0
	private readonly IPrimitiveModel<T> _model; //Field offset: 0x0
	private T _temporaryValue; //Field offset: 0x0

	public override event Action<T> OnValueSet
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public override T CurrentValue
	{
		 get { } //Length: 70
	}

	public override bool IsDirty
	{
		 get { } //Length: 185
	}

	public override T TemporaryValue
	{
		 get { } //Length: 5
		 set { } //Length: 28
	}

	public ChangeBufferPrimitiveModel`1(IPrimitiveModel<T> model) { }

	[CompilerGenerated]
	public override void add_OnValueSet(Action<T> value) { }

	public override void Apply() { }

	public override void Discard() { }

	public override T get_CurrentValue() { }

	public override bool get_IsDirty() { }

	public override T get_TemporaryValue() { }

	[CompilerGenerated]
	public override void remove_OnValueSet(Action<T> value) { }

	public override void set_TemporaryValue(T value) { }

	public override void SetTemporaryValueWithoutNotify(T value) { }

}

