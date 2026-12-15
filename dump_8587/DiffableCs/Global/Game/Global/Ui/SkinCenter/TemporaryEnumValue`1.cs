namespace Game.Global.UI.SkinCenter;

public abstract class TemporaryEnumValue : ITemporaryIdentified, IIdentified
{
	private readonly ReadOnlyEnum<T> _enum; //Field offset: 0x0
	protected T _value; //Field offset: 0x0
	[CompilerGenerated]
	private int <Version>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private T <LastCanApplyValue>k__BackingField; //Field offset: 0x0

	public override bool HasChanges
	{
		 get { } //Length: 83
	}

	public bool HasLastCanApplyChanges
	{
		 get { } //Length: 83
	}

	public override string Id
	{
		 get { } //Length: 73
		 set { } //Length: 376
	}

	public override string LastCanApplyId
	{
		 get { } //Length: 73
		 set { } //Length: 372
	}

	public T LastCanApplyValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string OriginalId
	{
		 get { } //Length: 92
	}

	public abstract T OriginalValue
	{
		 get { } //Length: 0
	}

	public T Value
	{
		 get { } //Length: 5
		 set { } //Length: 37
	}

	public private int Version
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected TemporaryEnumValue`1(ReadOnlyEnum<T> enum, T value) { }

	protected abstract void ClearNewlyUnlockedCountFor(T value) { }

	public override void ClearNewlyUnlockedFor(string id) { }

	public override bool get_HasChanges() { }

	public bool get_HasLastCanApplyChanges() { }

	public override string get_Id() { }

	public override string get_LastCanApplyId() { }

	[CompilerGenerated]
	public T get_LastCanApplyValue() { }

	public override string get_OriginalId() { }

	public abstract T get_OriginalValue() { }

	public T get_Value() { }

	[CompilerGenerated]
	public int get_Version() { }

	protected abstract int GetCryptoPriceToBuy(T value) { }

	public override int GetCryptoPriceToBuy() { }

	protected abstract int GetImprisonmentYearsRequired(T value) { }

	public override int GetImprisonmentYearsRequired(string id) { }

	public abstract int GetNewlyUnlockedCount() { }

	protected abstract int GetNewlyUnlockedCountFor(T value) { }

	public override int GetNewlyUnlockedCountFor(string id) { }

	public override ValueTuple<Int32, Int32> GetParts(string id) { }

	protected abstract ValueTuple<Int32, Int32> GetParts(T value) { }

	public override bool IsOwned(string id) { }

	protected abstract bool IsOwned(T value) { }

	public override void set_Id(string value) { }

	public override void set_LastCanApplyId(string value) { }

	[CompilerGenerated]
	public void set_LastCanApplyValue(T value) { }

	public void set_Value(T value) { }

	[CompilerGenerated]
	private void set_Version(int value) { }

	protected abstract void SetValue(T value) { }

	public override bool TryGetAchievementRequired(string id, out AchievementDescription achievementDescription) { }

	protected abstract bool TryGetAchievementRequired(T value, out AchievementDescription achievementDescription) { }

	public override bool TryGetItem(string id, out IEnumItem item) { }

}

