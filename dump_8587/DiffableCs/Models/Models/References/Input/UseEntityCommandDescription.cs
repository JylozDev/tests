namespace Models.References.Input;

public class UseEntityCommandDescription : EnumItem
{
	private static readonly Enum<UseEntityCommandDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <UnlockStart>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <UnlockStartWithLockpick>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <UnlockStop>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <Open>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <Close>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <EnterVehicle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <StartLeaveVehicle>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <StopLeaveVehicle>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <TakeLootStart>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <TakeLootStop>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ArrestStart>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ArrestStop>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <InterruptArrestingStart>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <InterruptArrestingStop>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <TakeLootNodeStart>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <TakeLootNodeStop>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ReviveCharacterStart>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ReviveCharacterStop>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <BreakCollider>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RefillEquipStart>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RefillEquipStop>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ArrestLootStart>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ArrestLootStop>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <TakeCargoStart>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <TakeCargoStop>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <SetDrillStart>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <SetDrillStop>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RemoveDrillStart>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RemoveDrillStop>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <GetAccessStart>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <GetAccessStop>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ResetAccessStart>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ResetAccessStop>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <CloseSafeStart>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <CloseSafeStop>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <UseSwitch>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <TakeCashStart>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <TakeCashStop>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <PutCargoInInventory>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RepairBreach>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RepairBreachStop>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ChargeCumulativeItem>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ChargeCumulativeItemStop>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RaidDefenseBlock>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RaidDefenseBlockStop>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RepairDefenseBlock>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RepairDefenseBlockStop>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <FirstAidCabinetUse>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <FirstAidCabinetUseStop>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <CargoProductionWorkbenchSetRecipeFromCargo>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <CargoProductionWorkbenchUnsetRecipe>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <CollectChargedCargoRewardStart>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <CollectChargedCargoRewardStop>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <EvictStart>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <EvictStop>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RemovePoopPileStart>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RemovePoopPileStop>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <UsePointOfInterestStart>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <UsePointOfInterestStop>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RepairLaunderingCableStart>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RepairLaunderingCableStop>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <HackSecurityPanelStart>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <HackSecurityPanelStop>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RepairSecurityPanelStart>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <RepairSecurityPanelStop>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <UseHideObjectStart>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <CheckHideObjectStart>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <UseHideObjectStop>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ForceArrestTargetStart>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private static readonly UseEntityCommandDescription <ForceArrestTargetStop>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly bool <CheckInteract>k__BackingField; //Field offset: 0x20

	public static UseEntityCommandDescription ArrestLootStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ArrestLootStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ArrestStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription ArrestStop
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription BreakCollider
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription CargoProductionWorkbenchSetRecipeFromCargo
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription CargoProductionWorkbenchUnsetRecipe
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ChargeCumulativeItem
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ChargeCumulativeItemStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription CheckHideObjectStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public bool CheckInteract
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static UseEntityCommandDescription Close
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription CloseSafeStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription CloseSafeStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription CollectChargedCargoRewardStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription CollectChargedCargoRewardStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription EnterVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<UseEntityCommandDescription> Enum
	{
		 get { } //Length: 78
	}

	public static UseEntityCommandDescription EvictStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription EvictStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription FirstAidCabinetUse
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription FirstAidCabinetUseStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ForceArrestTargetStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ForceArrestTargetStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription GetAccessStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription GetAccessStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription HackSecurityPanelStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription HackSecurityPanelStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription InterruptArrestingStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription InterruptArrestingStop
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription Open
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription PutCargoInInventory
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RaidDefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RaidDefenseBlockStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RefillEquipStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RefillEquipStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RemoveDrillStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RemoveDrillStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RemovePoopPileStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RemovePoopPileStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RepairBreach
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RepairBreachStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RepairDefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RepairDefenseBlockStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RepairLaunderingCableStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RepairLaunderingCableStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RepairSecurityPanelStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription RepairSecurityPanelStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ResetAccessStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ResetAccessStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ReviveCharacterStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription ReviveCharacterStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription SetDrillStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription SetDrillStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription StartLeaveVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription StopLeaveVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription TakeCargoStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription TakeCargoStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription TakeCashStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription TakeCashStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription TakeLootNodeStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription TakeLootNodeStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription TakeLootStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription TakeLootStop
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription UnlockStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription UnlockStartWithLockpick
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription UnlockStop
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UseEntityCommandDescription UseHideObjectStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription UseHideObjectStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription UsePointOfInterestStart
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription UsePointOfInterestStop
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static UseEntityCommandDescription UseSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	private static UseEntityCommandDescription() { }

	private UseEntityCommandDescription(string id, bool checkInteract = false) { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ArrestLootStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ArrestLootStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ArrestStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ArrestStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_BreakCollider() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_CargoProductionWorkbenchSetRecipeFromCargo() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_CargoProductionWorkbenchUnsetRecipe() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ChargeCumulativeItem() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ChargeCumulativeItemStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_CheckHideObjectStart() { }

	[CompilerGenerated]
	public bool get_CheckInteract() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_Close() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_CloseSafeStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_CloseSafeStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_CollectChargedCargoRewardStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_CollectChargedCargoRewardStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_EnterVehicle() { }

	public static ReadOnlyEnum<UseEntityCommandDescription> get_Enum() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_EvictStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_EvictStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_FirstAidCabinetUse() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_FirstAidCabinetUseStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ForceArrestTargetStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ForceArrestTargetStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_GetAccessStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_GetAccessStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_HackSecurityPanelStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_HackSecurityPanelStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_InterruptArrestingStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_InterruptArrestingStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_Open() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_PutCargoInInventory() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RaidDefenseBlock() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RaidDefenseBlockStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RefillEquipStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RefillEquipStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RemoveDrillStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RemoveDrillStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RemovePoopPileStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RemovePoopPileStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RepairBreach() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RepairBreachStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RepairDefenseBlock() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RepairDefenseBlockStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RepairLaunderingCableStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RepairLaunderingCableStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RepairSecurityPanelStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_RepairSecurityPanelStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ResetAccessStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ResetAccessStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ReviveCharacterStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_ReviveCharacterStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_SetDrillStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_SetDrillStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_StartLeaveVehicle() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_StopLeaveVehicle() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_TakeCargoStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_TakeCargoStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_TakeCashStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_TakeCashStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_TakeLootNodeStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_TakeLootNodeStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_TakeLootStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_TakeLootStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_UnlockStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_UnlockStartWithLockpick() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_UnlockStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_UseHideObjectStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_UseHideObjectStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_UsePointOfInterestStart() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_UsePointOfInterestStop() { }

	[CompilerGenerated]
	public static UseEntityCommandDescription get_UseSwitch() { }

}

