namespace Models.Models.ArrestTarget;

public class ArrestTargetModel
{
	private readonly IPrimitiveData<ArrestStateDescription> _arrestState; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _interruptArrestingEndTs; //Field offset: 0x20
	private int _copEntityId; //Field offset: 0x28
	private string _copName; //Field offset: 0x30
	private string _copClanTag; //Field offset: 0x38
	private readonly Dictionary<Int32, Int64> _handcuffEndTsByCop; //Field offset: 0x40
	private readonly ILinkedQueue<Int32> _handcuffingCops; //Field offset: 0x48
	private readonly Dictionary<Int32, Int64> _interruptArrestingEndTsByRobber; //Field offset: 0x50
	private readonly ILinkedQueue<Int32> _interruptArrestingRobbers; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IEventsSet<FoundCopData> <Cops>k__BackingField; //Field offset: 0x60

	public ArrestStateDescription ArrestState
	{
		 get { } //Length: 70
	}

	public string CopClanTag
	{
		 get { } //Length: 5
	}

	public int CopEntityId
	{
		 get { } //Length: 4
	}

	public string CopName
	{
		 get { } //Length: 5
	}

	public IEventsSet<FoundCopData> Cops
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long EndTs
	{
		 get { } //Length: 70
	}

	public long InterruptArrestingEndTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 505
	}

	public bool IsArrested
	{
		 get { } //Length: 177
	}

	public bool IsArrestFinished
	{
		 get { } //Length: 355
	}

	public bool IsArrestingActive
	{
		 get { } //Length: 315
	}

	public bool IsArrestingFromKnockout
	{
		 get { } //Length: 177
	}

	public bool IsBribed
	{
		 get { } //Length: 177
	}

	public bool IsGettingUpActive
	{
		 get { } //Length: 177
	}

	public bool IsHandcuffActive
	{
		 get { } //Length: 177
	}

	public bool IsInterruptArrestingActive
	{
		 get { } //Length: 143
	}

	public ArrestTargetModel(IPrimitiveData<ArrestStateDescription> arrestState, IPrimitiveData<Int64> endTs, IPrimitiveData<Int64> interruptArrestingEndTs) { }

	private void ClearCopsInfo() { }

	private void FinishArrest(long endTs, ArrestStateDescription arrestState) { }

	public void FinishArresting(long now) { }

	public void FinishArrestingByBribe(long now) { }

	public void FinishGettingUp() { }

	public void FinishHandcuff(long now, int copEntityId, string copName, string copClanTag, bool isFromKnockout) { }

	public void FinishInterruptArresting(long now, int robberEntityId) { }

	public ArrestStateDescription get_ArrestState() { }

	public string get_CopClanTag() { }

	public int get_CopEntityId() { }

	public string get_CopName() { }

	[CompilerGenerated]
	public IEventsSet<FoundCopData> get_Cops() { }

	public long get_EndTs() { }

	public long get_InterruptArrestingEndTs() { }

	public bool get_IsActive() { }

	public bool get_IsArrested() { }

	public bool get_IsArrestFinished() { }

	public bool get_IsArrestingActive() { }

	public bool get_IsArrestingFromKnockout() { }

	public bool get_IsBribed() { }

	public bool get_IsGettingUpActive() { }

	public bool get_IsHandcuffActive() { }

	public bool get_IsInterruptArrestingActive() { }

	public void InterruptHandcuff(int copEntityId) { }

	public void StartHandcuff(long now, int copEntityId) { }

	public void StartInterruptArresting(long now, int robberEntityId) { }

	public void StopArresting() { }

	public void StopInterruptArresting(int robberEntityId) { }

}

