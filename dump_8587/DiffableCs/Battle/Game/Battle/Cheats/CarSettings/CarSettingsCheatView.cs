namespace Game.Battle.Cheats.CarSettings;

public class CarSettingsCheatView : MonoBehaviour
{
	public float SuspensionRestLength; //Field offset: 0x20
	public float SuspensionUpperLimit; //Field offset: 0x24
	public float SuspensionLowerLimit; //Field offset: 0x28
	public float SuspensionSpringStiffnessPercent; //Field offset: 0x2C
	public float SuspensionSpringDamperCompressionPercent; //Field offset: 0x30
	public float SuspensionSpringDamperReboundPercent; //Field offset: 0x34
	public float WheelRadius; //Field offset: 0x38
	public AnimationCurve FWLongFrictionCurve; //Field offset: 0x40
	public AnimationCurve FWLatFrictionCurve; //Field offset: 0x48
	public float FWFrictionStiffness; //Field offset: 0x50
	public float FWBlockFrictionStiffness; //Field offset: 0x54
	public AnimationCurve BWLongFrictionCurve; //Field offset: 0x58
	public AnimationCurve BWLatFrictionCurve; //Field offset: 0x60
	public float BWFrictionStiffness; //Field offset: 0x68
	public float BWBlockFrictionStiffness; //Field offset: 0x6C
	public float FrictionForceApplyOffsetYAlongLinkDirection; //Field offset: 0x70
	public AnimationCurve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve; //Field offset: 0x78
	public float MaxSteeringAngle; //Field offset: 0x80
	public AnimationCurve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve; //Field offset: 0x88
	public float SteeringAngleChangeSpeed; //Field offset: 0x90
	public CarSettingsCheatTransmissionGear[] ForwardGears; //Field offset: 0x98
	public float DriveForceAcceleration; //Field offset: 0xA0
	public float ReverseDriveForceAcceleration; //Field offset: 0xA4
	public float BrakeForceAcceleration; //Field offset: 0xA8
	public long GearShiftDuration; //Field offset: 0xB0
	public long GearShiftCooldown; //Field offset: 0xB8
	public float NotFullGroundedAngularDrag; //Field offset: 0xC0
	public float FullGroundedAngularDragZ; //Field offset: 0xC4
	public float BurnoutStartMaxLinearVelocity; //Field offset: 0xC8
	public float BurnoutStartMaxAngularVelocity; //Field offset: 0xCC
	public float BurnoutMaxLinearVelocity; //Field offset: 0xD0
	public float BurnoutMaxAngularVelocity; //Field offset: 0xD4
	public float BurnoutTorqueAcceleration; //Field offset: 0xD8
	public float BurnoutRotationAxisPairFrictionStiffness; //Field offset: 0xDC
	public float BurnoutOuterFrictionStiffness; //Field offset: 0xE0
	public long EngineStartDuration; //Field offset: 0xE8
	public long EngineStopDuration; //Field offset: 0xF0
	public float EngineMinNormalizedSpeedForHandling; //Field offset: 0xF8
	public CarSettingsCheatUpgradesItem[] UpgradesEcu; //Field offset: 0x100
	public CarSettingsCheatUpgradesItem[] UpgradesEngineCooling; //Field offset: 0x108
	public CarSettingsCheatUpgradesItem[] UpgradesSteeringRack; //Field offset: 0x110
	public CarSettingsCheatUpgradesItem[] UpgradesSuspension; //Field offset: 0x118
	public CarSettingsCheatUpgradesItem[] UpgradesTurbocharger; //Field offset: 0x120
	public bool FillSuspensionWithReferencesData; //Field offset: 0x128
	public bool FillSuspensionWithOverrideData; //Field offset: 0x129
	public bool SetNewSuspensionSettings; //Field offset: 0x12A
	public bool FillTireFrictionWithReferencesData; //Field offset: 0x12B
	public bool FillTireFrictionWithOverrideData; //Field offset: 0x12C
	public bool SetNewTireFrictionSettings; //Field offset: 0x12D
	public bool FillSteeringWithReferencesData; //Field offset: 0x12E
	public bool FillSteeringWithOverrideData; //Field offset: 0x12F
	public bool SetNewSteeringSettings; //Field offset: 0x130
	public bool FillTransmissionWithReferencesData; //Field offset: 0x131
	public bool FillTransmissionWithOverrideData; //Field offset: 0x132
	public bool SetNewTransmissionSettings; //Field offset: 0x133
	public bool FillPhysicsDragWithReferencesData; //Field offset: 0x134
	public bool FillPhysicsDragWithOverrideData; //Field offset: 0x135
	public bool SetNewPhysicsDragSettings; //Field offset: 0x136
	public bool FillBurnoutWithReferencesData; //Field offset: 0x137
	public bool FillBurnoutWithOverrideData; //Field offset: 0x138
	public bool SetNewBurnoutSettings; //Field offset: 0x139
	public bool FillEngineWithReferencesData; //Field offset: 0x13A
	public bool FillEngineWithOverrideData; //Field offset: 0x13B
	public bool SetNewEngineSettings; //Field offset: 0x13C
	public bool FillUpgradesWithReferencesData; //Field offset: 0x13D
	public bool FillUpgradesWithOverrideData; //Field offset: 0x13E
	public bool SetNewUpgradesSettings; //Field offset: 0x13F
	public int SelectedCarIndex; //Field offset: 0x140

	public CarSettingsCheatView() { }

}

