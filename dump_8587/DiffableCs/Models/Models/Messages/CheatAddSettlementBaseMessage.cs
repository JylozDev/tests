namespace Models.Messages;

public class CheatAddSettlementBaseMessage : Message
{
	private readonly IPrimitiveData<Int32> _spotIndex; //Field offset: 0x20
	private readonly IPrimitiveData<MainBuildingDescription> _mainBuilding; //Field offset: 0x28
	private readonly IPrimitiveData<CompoundWallDescription> _compoundWall; //Field offset: 0x30
	private readonly IPrimitiveData<OutbuildingDescription> _outbuilding0; //Field offset: 0x38
	private readonly IPrimitiveData<OutbuildingDescription> _outbuilding1; //Field offset: 0x40
	private readonly IPrimitiveData<Boolean> _useFullFillingPreset; //Field offset: 0x48

	public CompoundWallDescription CompoundWall
	{
		 get { } //Length: 181
	}

	public MainBuildingDescription MainBuilding
	{
		 get { } //Length: 181
	}

	public OutbuildingDescription Outbuilding0
	{
		 get { } //Length: 70
	}

	public OutbuildingDescription Outbuilding1
	{
		 get { } //Length: 70
	}

	public int SpotIndex
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public bool UseFullFillingPreset
	{
		 get { } //Length: 70
	}

	public CheatAddSettlementBaseMessage(int spotIndex, MainBuildingDescription mainBuilding, CompoundWallDescription compoundWall, OutbuildingDescription outbuilding0, OutbuildingDescription outbuilding1, bool useFullFillingPreset) { }

	public CheatAddSettlementBaseMessage() { }

	public CompoundWallDescription get_CompoundWall() { }

	public MainBuildingDescription get_MainBuilding() { }

	public OutbuildingDescription get_Outbuilding0() { }

	public OutbuildingDescription get_Outbuilding1() { }

	public int get_SpotIndex() { }

	public virtual string get_Type() { }

	public bool get_UseFullFillingPreset() { }

}

