namespace Game.Battle.Cheats.HelicopterSettings;

public class HelicopterSettingsCheatView : MonoBehaviour
{
	public long EngineStartDuration; //Field offset: 0x20
	public long EngineStopDuration; //Field offset: 0x28
	public float EngineMinNormalizedSpeedForHandling; //Field offset: 0x30
	public float MainRotorCruiseAcceleration; //Field offset: 0x34
	public float MainRotorThrustMaxAcceleration; //Field offset: 0x38
	public float MainRotorThrustMaxDeceleration; //Field offset: 0x3C
	public float MaxPositiveVerticalVelocity; //Field offset: 0x40
	public float MaxNegativeVerticalVelocity; //Field offset: 0x44
	public float MaxHeightSoft; //Field offset: 0x48
	public float MaxHeightHard; //Field offset: 0x4C
	public float LinearVelocityDamping; //Field offset: 0x50
	public float RotationResistanceAroundX; //Field offset: 0x54
	public float RotationResistanceAroundY; //Field offset: 0x58
	public float RotationResistanceAroundZ; //Field offset: 0x5C
	public float TiltAccelerationAroundX; //Field offset: 0x60
	public float TiltAccelerationAroundZ; //Field offset: 0x64
	public float RotationAccelerationAroundY; //Field offset: 0x68
	public float MaxTiltAngleDegree; //Field offset: 0x6C
	public float TiltAdditionalForceModifier; //Field offset: 0x70
	public float SideSlipForceModifier; //Field offset: 0x74
	public float SideSlipTorqueModifier; //Field offset: 0x78
	public float SuspensionRestLength; //Field offset: 0x7C
	public float SuspensionUpperLimit; //Field offset: 0x80
	public float SuspensionLowerLimit; //Field offset: 0x84
	public float SuspensionSpringStiffnessPercent; //Field offset: 0x88
	public float SuspensionSpringDamperCompressionPercent; //Field offset: 0x8C
	public float SuspensionSpringDamperReboundPercent; //Field offset: 0x90
	public float WheelRadius; //Field offset: 0x94
	public float FrictionAcceleration; //Field offset: 0x98
	public bool FillHandlingWithReferencesData; //Field offset: 0x9C
	public bool FillHandlingWithOverrideData; //Field offset: 0x9D
	public bool SetNewHandlingSettings; //Field offset: 0x9E
	public bool FillSuspensionWithReferencesData; //Field offset: 0x9F
	public bool FillSuspensionWithOverrideData; //Field offset: 0xA0
	public bool SetNewSuspensionSettings; //Field offset: 0xA1
	public bool FillChassisWithReferencesData; //Field offset: 0xA2
	public bool FillChassisWithOverrideData; //Field offset: 0xA3
	public bool SetNewChassisSettings; //Field offset: 0xA4
	public bool FillEngineWithReferencesData; //Field offset: 0xA5
	public bool FillEngineWithOverrideData; //Field offset: 0xA6
	public bool SetNewEngineSettings; //Field offset: 0xA7
	public int SelectedHelicopterIndex; //Field offset: 0xA8

	public HelicopterSettingsCheatView() { }

}

