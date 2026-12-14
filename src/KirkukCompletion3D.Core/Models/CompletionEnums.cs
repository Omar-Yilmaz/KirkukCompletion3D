namespace KirkukCompletion3D.Core.Models;

public enum DepthUnit
{
    Meters,
    Feet
}

public enum FlowDirectionMode
{
    ProductionUpward,
    InjectionDownward
}

public enum ReservoirRockType
{
    FracturedCarbonate,
    VuggyDolomite,
    UnconsolidatedSandstone,
    TightCarbonate,
    ShalySandstone
}

public enum ElementCategory
{
    Wellhead,
    Casing,
    Cement,
    Liner,
    Tubing,
    Packer,
    FlowControl,
    Perforation,
    SandControl,
    ArtificialLift,
    Formation
}

public enum CompletionElementKind
{
    ChristmasTree,
    SurfaceCasing,
    IntermediateCasing,
    ProductionCasing,
    CementSheath,
    LinerHanger,
    ProductionLiner,
    SlottedLiner,
    ProductionTubing,
    SecondaryTubing,
    BlastJoint,
    ProductionPacker,
    DualPacker,
    SwellablePacker,
    SumpPacker,
    SlidingSideDoor,
    LandingNipple,
    SubsurfaceSafetyValve,
    GasLiftMandrel,
    PerforationZone,
    WireWrappedScreen,
    GravelPack,
    EspPump,
    EspGasSeparator,
    EspSeal,
    EspMotor,
    EspPowerCable,
    DownholeSensor,
    ReservoirRock,
    OpenHolePayZone
}

public enum ValidationSeverity
{
    Info,
    Warning,
    Error
}
