namespace KirkukCompletion3D.Core.Models;

/// <summary>
/// Petrophysical and fluid properties of the producing formation driving
/// 3D rock texture rendering, hydraulic diffusivity (eta), and radius of investigation.
/// </summary>
public sealed class ReservoirProperties
{
    public ReservoirRockType RockType { get; set; } = ReservoirRockType.FracturedCarbonate;

    /// <summary>Effective porosity in percent (1% to 40%).</summary>
    public double PorosityPercent { get; set; } = 22.0;

    /// <summary>Effective permeability in millidarcies (0.1 mD to 5000 mD).</summary>
    public double PermeabilityMd { get; set; } = 350.0;

    /// <summary>Fluid viscosity in centipoise (cP).</summary>
    public double ViscosityCp { get; set; } = 1.2;

    /// <summary>Total system compressibility in 10^-6 psi^-1 (e.g., 15 means 15e-6 psi^-1).</summary>
    public double TotalCompressibilityMicroPsi { get; set; } = 15.0;

    /// <summary>Initial reservoir pressure in psia.</summary>
    public double ReservoirPressurePsi { get; set; } = 1850.0;

    /// <summary>Flowing bottomhole pressure in psia.</summary>
    public double FlowingBhpPsi { get; set; } = 1250.0;

    /// <summary>Elapsed production/transient time in hours for diffusivity radius of investigation.</summary>
    public double DiffusivityTimeHours { get; set; } = 24.0;

    public ReservoirProperties Clone() => new()
    {
        RockType = RockType,
        PorosityPercent = PorosityPercent,
        PermeabilityMd = PermeabilityMd,
        ViscosityCp = ViscosityCp,
        TotalCompressibilityMicroPsi = TotalCompressibilityMicroPsi,
        ReservoirPressurePsi = ReservoirPressurePsi,
        FlowingBhpPsi = FlowingBhpPsi,
        DiffusivityTimeHours = DiffusivityTimeHours
    };
}
