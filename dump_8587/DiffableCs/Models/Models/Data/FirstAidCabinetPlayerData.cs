namespace Models.Data;

public class FirstAidCabinetPlayerData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OutbuildingSlotDescription, ISetData`1<FirstAidCabinetSlotDescription>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ISetData<FirstAidCabinetSlotDescription> <.ctor>b__0_0(OutbuildingSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly DictionaryData<OutbuildingSlotDescription, ISetData`1<FirstAidCabinetSlotDescription>> <OutbuildingFirstAidCabinets>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SetData<FirstAidCabinetSlotDescription> <MainBuildingFirstAidCabinets>k__BackingField; //Field offset: 0x28

	public SetData<FirstAidCabinetSlotDescription> MainBuildingFirstAidCabinets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<OutbuildingSlotDescription, ISetData`1<FirstAidCabinetSlotDescription>> OutbuildingFirstAidCabinets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FirstAidCabinetPlayerData() { }

	[CompilerGenerated]
	public SetData<FirstAidCabinetSlotDescription> get_MainBuildingFirstAidCabinets() { }

	[CompilerGenerated]
	public DictionaryData<OutbuildingSlotDescription, ISetData`1<FirstAidCabinetSlotDescription>> get_OutbuildingFirstAidCabinets() { }

}

