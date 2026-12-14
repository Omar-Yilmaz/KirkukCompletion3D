using KirkukCompletion3D.Core.Models;

namespace KirkukCompletion3D.Core.Services;

/// <summary>
/// Curated catalog of 12 verified Kirkuk &amp; Iraqi oilfield completion presets
/// grounded in published Iraqi petroleum engineering literature.
/// </summary>
public static class IraqPresetCatalog
{
    public static IReadOnlyList<CompletionPreset> GetDefaultPresets() =>
    [
        CreateKirkukOpenHole(),
        CreateKhabazCasedPerforated(),
        CreateKhurmalaHorizontalSlottedLiner(),
        CreateDualZoneMultiPay(),
        CreateSingleStringSelectiveMultiZone(),
        CreateKorMorGasCondensate(),
        CreateTawkeHorizontalFractured(),
        CreateRumailaEspArtificialLift(),
        CreateGasLiftCompletion(),
        CreateWaterInjectionGre(),
        CreateZubairNahrUmrSandControl(),
        CreateMonoboreSlimHole()
    ];

    public static CompletionPreset CreateBlankCustomTemplate() => new()
    {
        Id = "custom-blank",
        Name = "Custom Well Completion Design",
        ShortTitle = "Custom Design",
        FieldName = "Kirkuk / User Field",
        RegionTag = "Custom Builder",
        FormationSummary = "User-Defined Reservoir Interval",
        Description = "User-designed well completion built from scratch in the Kirkuk 3D Completion Designer.",
        EngineeringNotes = "Add casings, cement, tubing, packers, perforations, screens, gas-lift mandrels, or ESP elements and verify clearance warnings in real time.",
        ReferenceCitation = "University of Kirkuk — College of Engineering, Petroleum Engineering Dept.",
        TotalDepthMeters = 1500,
        ReservoirTopMeters = 1320,
        ReservoirBottomMeters = 1440,
        IsCustomDesign = true,
        Elements =
        [
            new() { Name = "Christmas Tree / Wellhead", Description = "Surface wellhead assembly & master valves", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -35, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Production Casing (7\")", Description = "7\" Production casing string to TD", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 1480, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#64748B", DefaultColorHex = "#64748B", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Primary cement sheath isolating production casing", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 1480, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Production Tubing (3-1/2\")", Description = "3-1/2\" OD (2.992\" ID) production tubing string", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 1310, OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Production Packer", Description = "7\" x 3-1/2\" hydraulic/mechanical production packer", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 1285, BottomDepthMeters = 1300, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Reservoir Formation", Description = "Target hydrocarbon-bearing pay zone", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 1320, BottomDepthMeters = 1440, OuterDiameterInches = 24.0, InnerDiameterInches = 8.5, ColorHex = "#D97706", DefaultColorHex = "#D97706", Opacity = 0.45, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateKirkukOpenHole() => new()
    {
        Id = "kirkuk-open-hole",
        Reservoir = new() { RockType = ReservoirRockType.FracturedCarbonate, PorosityPercent = 22.0, PermeabilityMd = 650.0, ViscosityCp = 1.1, TotalCompressibilityMicroPsi = 15.0, ReservoirPressurePsi = 1650, FlowingBhpPsi = 1280, DiffusivityTimeHours = 24 },
        Name = "Open-Hole (Barefoot) Fractured Carbonate",
        ShortTitle = "01. Open-Hole (Kirkuk)",
        FieldName = "Kirkuk Field — Baba & Avanah Domes",
        RegionTag = "Kirkuk, Iraq",
        FormationSummary = "Oligocene Kirkuk Group (Main Limestone) & Eocene Avanah",
        Description = "Classic barefoot open-hole completion widely used in the competent, naturally fractured Tertiary Main Limestone of Kirkuk's Baba and Avanah Domes, maximizing direct fracture-to-wellbore inflow without perforation skin.",
        EngineeringNotes = "• Reservoir: Fractured carbonate (porosity >20%, permeability up to 1,000 mD).\n• Production casing (7\") is cemented right at the top of the Avanah/Main Limestone pay zone (980 m).\n• Standard Kirkuk 3-1/2\" OD (2.992\" ID) tubing anchored by a production packer at 940 m.\n• Ideal for consolidated rock with minimal sand production.",
        ReferenceCitation = "Mackertich & Samarrai (2015), GeoArabia 20(2); Altaher et al. (2024), IGJ 57(2A); Well K-442 Report.",
        TotalDepthMeters = 1085,
        ReservoirTopMeters = 980,
        ReservoirBottomMeters = 1075,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "Christmas Tree / Wellhead", Description = "Surface production tree & master valves", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -30, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Surface Casing (13-3/8\")", Description = "13-3/8\" surface casing across shallow Fars beds", Category = ElementCategory.Casing, Kind = CompletionElementKind.SurfaceCasing, TopDepthMeters = 0, BottomDepthMeters = 250, OuterDiameterInches = 13.375, InnerDiameterInches = 12.415, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" casing isolating Lower Fars / Saliferous beds", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 880, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#64748B", DefaultColorHex = "#64748B", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" casing seated at top of Main Limestone pay (980 m)", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 980, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Primary annular cement behind 7\" production casing", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 980, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Production Tubing (3-1/2\")", Description = "Kirkuk standard 3-1/2\" OD (2.992\" ID) production string", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 955, OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Production Packer", Description = "7\" x 3-1/2\" retrievable production packer at 940 m", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 935, BottomDepthMeters = 948, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Landing Nipple (X-Profile)", Description = "Wireline seating nipple for BHP gauges & plugs", Category = ElementCategory.FlowControl, Kind = CompletionElementKind.LandingNipple, TopDepthMeters = 949, BottomDepthMeters = 955, OuterDiameterInches = 4.1, InnerDiameterInches = 2.81, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "Open-Hole Pay Zone (6-1/8\")", Description = "Barefoot fractured Main Limestone interval (980–1,075 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.OpenHolePayZone, TopDepthMeters = 980, BottomDepthMeters = 1075, OuterDiameterInches = 22.0, InnerDiameterInches = 6.125, ColorHex = "#D97706", DefaultColorHex = "#D97706", Opacity = 0.55, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateKhabazCasedPerforated() => new()
    {
        Id = "khabaz-cased-perforated",
        Reservoir = new() { RockType = ReservoirRockType.VuggyDolomite, PorosityPercent = 18.5, PermeabilityMd = 140.0, ViscosityCp = 1.3, TotalCompressibilityMicroPsi = 14.0, ReservoirPressurePsi = 3150, FlowingBhpPsi = 2450, DiffusivityTimeHours = 24 },
        Name = "Cased & Perforated Single-String (Sour Service)",
        ShortTitle = "02. Cased & Perf (Khabaz)",
        FieldName = "Khabaz-34 / Bai Hassan / Jambour",
        RegionTag = "Kirkuk, Iraq",
        FormationSummary = "Tertiary Jeribe/Azkand (2,211–2,285 m) & Cretaceous Mauddud/Shuaiba",
        Description = "Actual Khabaz-34 four-string cased-and-perforated completion designed for overpressured saliferous beds and sour H₂S carbonate production, enabling selective perforation, acid stimulation, and water/gas shutoff.",
        EngineeringNotes = "• Actual Khabaz-34 casing seats: 13-3/8\" @ 250 m (Injana), 9-5/8\" @ 1,840 m (Upper Red Beds), 7\" @ 2,211 m (above Jeribe), 4-1/2\" liner @ 2,285 m (Azkand).\n• H₂S levels: 14 ppm (Tertiary), 200–1,628 ppm (Mauddud at 2,917 m), 218–880 ppm (Shuaiba at 3,102 m) — requires NACE MR0175 sour-service CRA tubing.\n• Includes Sliding Side-Door (SSD) above packer for circulation/kill operations.",
        ReferenceCitation = "Amin & Alhaleem (2018), IJCPE Vol. 19 No. 4, pp. 47–53 (Well Khabaz-34, NOC Kirkuk).",
        TotalDepthMeters = 2300,
        ReservoirTopMeters = 2215,
        ReservoirBottomMeters = 2285,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "Sour-Service Christmas Tree", Description = "H₂S-rated API 6A wellhead & choke assembly", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -45, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Surface Casing (13-3/8\")", Description = "13-3/8\" casing in 17-1/2\" hole @ 250 m (Injana)", Category = ElementCategory.Casing, Kind = CompletionElementKind.SurfaceCasing, TopDepthMeters = 0, BottomDepthMeters = 250, OuterDiameterInches = 13.375, InnerDiameterInches = 12.415, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" casing in 12-1/4\" hole @ 1,840 m (Upper Red Beds)", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1840, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#64748B", DefaultColorHex = "#64748B", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" casing in 8-1/2\" hole @ 2,211 m (Marker T13 above Jeribe)", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 2211, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath (7\" & 4-1/2\")", Description = "Full zonal-isolation cement behind casing & liner", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 2285, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Liner Hanger (7\" × 4-1/2\")", Description = "Hydraulic liner hanger & packer at 2,150 m", Category = ElementCategory.Liner, Kind = CompletionElementKind.LinerHanger, TopDepthMeters = 2145, BottomDepthMeters = 2162, OuterDiameterInches = 6.1, InnerDiameterInches = 4.5, ColorHex = "#8B5CF6", DefaultColorHex = "#8B5CF6" },
            new() { Name = "Production Liner (4-1/2\")", Description = "4-1/2\" liner in 6\" hole @ 2,285 m (Azkand)", Category = ElementCategory.Liner, Kind = CompletionElementKind.ProductionLiner, TopDepthMeters = 2150, BottomDepthMeters = 2285, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#7C3AED", DefaultColorHex = "#7C3AED", CutawayEligible = true },
            new() { Name = "CRA Tubing (2-7/8\" / 2.44\" ID)", Description = "Sour-service corrosion-resistant production tubing", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 2140, OuterDiameterInches = 2.875, InnerDiameterInches = 2.441, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Sliding Side-Door (SSD)", Description = "Wireline-shifted sleeve for circulation/kill at 2,085 m", Category = ElementCategory.FlowControl, Kind = CompletionElementKind.SlidingSideDoor, TopDepthMeters = 2080, BottomDepthMeters = 2094, OuterDiameterInches = 3.7, InnerDiameterInches = 2.44, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "Production Packer (7\" × 2-7/8\")", Description = "Permanent/retrievable sour-service packer at 2,115 m", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 2110, BottomDepthMeters = 2128, OuterDiameterInches = 6.1, InnerDiameterInches = 2.875, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Perforated Interval (Azkand)", Description = "Deep-penetrating shaped-charge perforation tunnels (2,225–2,275 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 2225, BottomDepthMeters = 2275, OuterDiameterInches = 14.0, InnerDiameterInches = 4.5, ColorHex = "#F97316", DefaultColorHex = "#F97316" },
            new() { Name = "Azkand Carbonate Pay", Description = "Tertiary carbonate reservoir rock (2,215–2,285 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 2215, BottomDepthMeters = 2285, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#B45309", DefaultColorHex = "#B45309", Opacity = 0.48, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateKhurmalaHorizontalSlottedLiner() => new()
    {
        Id = "khurmala-horizontal-liner",
        Reservoir = new() { RockType = ReservoirRockType.FracturedCarbonate, PorosityPercent = 25.0, PermeabilityMd = 38.5, ViscosityCp = 1.4, TotalCompressibilityMicroPsi = 16.0, ReservoirPressurePsi = 1233, FlowingBhpPsi = 735, DiffusivityTimeHours = 48 },
        Name = "Horizontal Slotted-Liner & Swellable Packers",
        ShortTitle = "03. Horizontal (Khurmala)",
        FieldName = "Kirkuk Field — Khurmala Dome (Well H1)",
        RegionTag = "Kirkuk, Iraq",
        FormationSummary = "Avanah / Khurmala Carbonate (TVD 978 m, Lateral L = 610 m)",
        Description = "Vertical-to-horizontal well conversion modeled for Khurmala Dome to delay bottom-water coning and increase productivity index up to 5.2× and 3-year net profit by 1.9× compared to vertical well V1.",
        EngineeringNotes = "• Actual Khurmala H1 trajectory: KOP 780 m → Build (919 m MD / 899 m TVD → 1,011 m MD / 952 m TVD) → Heel 1,100 m MD (978 m TVD) → Toe 1,710 m MD (L = 610 m).\n• Reservoir: Pr = 8.5 MPa, T = 322 K, k = 38.5 mD, φ = 25%, h = 95 m, 35° API, GOR = 70 sm³/sm³.\n• Swellable open-hole packers compartmentalize the 4-1/2\" slotted liner to isolate early water breakthrough zones.",
        ReferenceCitation = "Altaher, Hamoudi, Abdul-Majeed & Almahdawi (2024), Iraqi Geological Journal 57(2A), 249–266.",
        TotalDepthMeters = 1710,
        ReservoirTopMeters = 930,
        ReservoirBottomMeters = 1025,
        IsHorizontal = true,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Trajectory =
        [
            new(0, 0, 0),
            new(780, 780, 0),
            new(919, 899, 68),
            new(1011, 952, 143),
            new(1100, 978, 228),
            new(1710, 978, 838)
        ],
        Elements =
        [
            new() { Name = "Christmas Tree / Wellhead", Description = "Surface horizontal-well production tree", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -35, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" casing set to Kick-Off Point (780 m MD)", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 780, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#64748B", DefaultColorHex = "#64748B", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" casing cemented through build curve to heel (1,100 m MD)", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 1100, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Cemented build section to horizontal heel", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 1100, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.8, CutawayEligible = true },
            new() { Name = "Production Tubing (3-1/2\")", Description = "3-1/2\" OD (2.992\" ID) production tubing to curve heel", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 1045, OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Production Packer", Description = "Hydraulic packer set above heel (1,025 m MD)", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 1018, BottomDepthMeters = 1034, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Liner Hanger", Description = "7\" × 4-1/2\" liner hanger at 1,060 m MD", Category = ElementCategory.Liner, Kind = CompletionElementKind.LinerHanger, TopDepthMeters = 1055, BottomDepthMeters = 1072, OuterDiameterInches = 6.1, InnerDiameterInches = 4.5, ColorHex = "#8B5CF6", DefaultColorHex = "#8B5CF6" },
            new() { Name = "Slotted Liner (4-1/2\")", Description = "610 m horizontal slotted liner across Khurmala carbonate (1,100–1,710 m MD)", Category = ElementCategory.Liner, Kind = CompletionElementKind.SlottedLiner, TopDepthMeters = 1065, BottomDepthMeters = 1710, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "Swellable Isolation Packer #1", Description = "Open-hole zonal isolation packer at 1,280 m MD", Category = ElementCategory.Packer, Kind = CompletionElementKind.SwellablePacker, TopDepthMeters = 1272, BottomDepthMeters = 1288, OuterDiameterInches = 6.0, InnerDiameterInches = 4.5, ColorHex = "#EC4899", DefaultColorHex = "#EC4899" },
            new() { Name = "Swellable Isolation Packer #2", Description = "Open-hole zonal isolation packer at 1,490 m MD", Category = ElementCategory.Packer, Kind = CompletionElementKind.SwellablePacker, TopDepthMeters = 1482, BottomDepthMeters = 1498, OuterDiameterInches = 6.0, InnerDiameterInches = 4.5, ColorHex = "#EC4899", DefaultColorHex = "#EC4899" },
            new() { Name = "Khurmala Carbonate Lateral Pay", Description = "95 m thick Khurmala carbonate pay zone (TVD ~978 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 1100, BottomDepthMeters = 1710, OuterDiameterInches = 20.0, InnerDiameterInches = 6.125, ColorHex = "#D97706", DefaultColorHex = "#D97706", Opacity = 0.42, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateDualZoneMultiPay() => new()
    {
        Id = "iraq-dual-zone",
        Reservoir = new() { RockType = ReservoirRockType.VuggyDolomite, PorosityPercent = 20.0, PermeabilityMd = 220.0, ViscosityCp = 1.2, TotalCompressibilityMicroPsi = 15.0, ReservoirPressurePsi = 3400, FlowingBhpPsi = 2600, DiffusivityTimeHours = 24 },
        Name = "Dual-String Multi-Pay Completion",
        ShortTitle = "04. Dual-String (Multi-Pay)",
        FieldName = "Kirkuk / Khabaz / Rumaila Stacked Pay",
        RegionTag = "Northern & Southern Iraq",
        FormationSummary = "Upper Zone A (Tertiary / Mishrif) + Lower Zone B (Cretaceous Mauddud / Zubair)",
        Description = "Parallel dual-tubing completion enabling simultaneous, independent production from two stacked Iraqi reservoirs with different reservoir pressures without cross-flow.",
        EngineeringNotes = "• Upper Dual-Bore Packer (2,165 m) seals both Short & Long strings; Lower Single-Bore Packer (2,880 m) isolates Zone B.\n• Heavy-wall Blast Joint protects the Long String opposite the Upper Zone perforations (2,220–2,280 m).\n• Prevents high-pressure lower zone from cross-flowing into depleted upper zone.",
        ReferenceCitation = "Amin & Alhaleem (2018), Khabaz Stratigraphy; Abdulkadhim & Al-Obaidi (2023), IGJ 56(2E) Multilayer Iraq Study.",
        TotalDepthMeters = 3020,
        ReservoirTopMeters = 2220,
        ReservoirBottomMeters = 2970,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "Dual-Bore Christmas Tree", Description = "Dual master-valve tree for independent Short & Long strings", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -55, BottomDepthMeters = 0, OuterDiameterInches = 20.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" intermediate casing to 1,850 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1850, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" production casing cemented to 3,000 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 3000, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Primary cement isolating both stacked reservoirs", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 3000, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Long String Tubing (2-3/8\")", Description = "Primary tubing producing Lower Zone B (0–2,905 m)", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 2905, OuterDiameterInches = 2.375, InnerDiameterInches = 1.995, RadialOffsetInches = 1.35, RadialOffsetAngleDeg = 0, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Short String Tubing (2-3/8\")", Description = "Secondary parallel tubing producing Upper Zone A (0–2,205 m)", Category = ElementCategory.Tubing, Kind = CompletionElementKind.SecondaryTubing, TopDepthMeters = 0, BottomDepthMeters = 2205, OuterDiameterInches = 2.375, InnerDiameterInches = 1.995, RadialOffsetInches = 1.35, RadialOffsetAngleDeg = 180, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
            new() { Name = "Upper Dual-Bore Packer", Description = "Dual-string hydraulic packer at 2,165 m", Category = ElementCategory.Packer, Kind = CompletionElementKind.DualPacker, TopDepthMeters = 2158, BottomDepthMeters = 2178, OuterDiameterInches = 6.1, InnerDiameterInches = 2.4, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Blast Joint (Erosion Shield)", Description = "Thick-wall alloy sleeve protecting Long String opposite Upper Perfs", Category = ElementCategory.FlowControl, Kind = CompletionElementKind.BlastJoint, TopDepthMeters = 2215, BottomDepthMeters = 2285, OuterDiameterInches = 2.95, InnerDiameterInches = 1.995, RadialOffsetInches = 1.35, RadialOffsetAngleDeg = 0, ColorHex = "#A855F7", DefaultColorHex = "#A855F7" },
            new() { Name = "Lower Single-Bore Packer", Description = "Permanent isolation packer separating Zone A & Zone B (2,880 m)", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 2872, BottomDepthMeters = 2892, OuterDiameterInches = 6.1, InnerDiameterInches = 2.375, ColorHex = "#059669", DefaultColorHex = "#059669" },
            new() { Name = "Upper Zone A Perforations", Description = "Upper reservoir perforated interval (2,220–2,280 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 2220, BottomDepthMeters = 2280, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#F97316", DefaultColorHex = "#F97316" },
            new() { Name = "Lower Zone B Perforations", Description = "Lower reservoir perforated interval (2,920–2,970 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 2920, BottomDepthMeters = 2970, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#FB7185", DefaultColorHex = "#FB7185" },
            new() { Name = "Upper Reservoir Zone A", Description = "Upper stacked carbonate/sandstone pay (2,215–2,285 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 2215, BottomDepthMeters = 2285, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#D97706", DefaultColorHex = "#D97706", Opacity = 0.45, CutawayEligible = true },
            new() { Name = "Lower Reservoir Zone B", Description = "Lower stacked Cretaceous pay (2,915–2,975 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 2915, BottomDepthMeters = 2975, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#9A3412", DefaultColorHex = "#9A3412", Opacity = 0.45, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateSingleStringSelectiveMultiZone() => new()
    {
        Id = "iraq-single-selective",
        Reservoir = new() { RockType = ReservoirRockType.VuggyDolomite, PorosityPercent = 19.0, PermeabilityMd = 180.0, ViscosityCp = 1.5, TotalCompressibilityMicroPsi = 15.0, ReservoirPressurePsi = 2950, FlowingBhpPsi = 2200, DiffusivityTimeHours = 24 },
        Name = "Single-String Selective Multi-Zone (Dual Packers + SSD)",
        ShortTitle = "05. Single-Selective (Bai Hassan)",
        FieldName = "Bai Hassan / Kirkuk / West Qurna-1",
        RegionTag = "Kirkuk & Basra, Iraq",
        FormationSummary = "Two Stacked Carbonate Units Managed via Wireline Sliding Sleeves",
        Description = "Cost-effective single-tubing selective completion using two isolation packers and wireline-shifted Sliding Side-Doors (SSDs) to open or shut off individual stacked zones without a workover rig.",
        EngineeringNotes = "• Lower zone flows through tubing tailpipe; upper zone flows into tubing only when the Upper SSD (1,990 m) is shifted open by slickline.\n• Lower cost and lower mechanical complexity than a dual-string completion inside 7\" casing.\n• Widely used when zones are produced sequentially or commingled selectively.",
        ReferenceCitation = "University of Kirkuk Well Completion Curriculum; West Qurna-1 / Bai Hassan Multi-Layer Carbonate Practice.",
        TotalDepthMeters = 2260,
        ReservoirTopMeters = 1970,
        ReservoirBottomMeters = 2210,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "Christmas Tree / Wellhead", Description = "Single-bore surface tree with slickline lubricator flange", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -40, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" intermediate casing to 1,500 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1500, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" production casing cemented to 2,250 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 2250, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Primary cement isolating upper & lower zones", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 2250, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Production Tubing (3-1/2\")", Description = "Single 3-1/2\" tubing string spanning both zones (0–2,140 m)", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 2140, OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Upper Isolation Packer", Description = "7\" × 3-1/2\" hydraulic packer above Zone 1 (1,945 m)", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 1938, BottomDepthMeters = 1954, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Selective Sliding Side-Door (Zone 1)", Description = "Wireline-actuated SSD controlling Zone 1 inflow (1,990 m)", Category = ElementCategory.FlowControl, Kind = CompletionElementKind.SlidingSideDoor, TopDepthMeters = 1982, BottomDepthMeters = 1998, OuterDiameterInches = 4.2, InnerDiameterInches = 2.99, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "Lower Isolation Packer", Description = "7\" × 3-1/2\" isolation packer between Zone 1 & Zone 2 (2,115 m)", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 2108, BottomDepthMeters = 2124, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#059669", DefaultColorHex = "#059669" },
            new() { Name = "Bottom Landing Nipple", Description = "Slickline plug nipple to shut off Zone 2 when needed (2,135 m)", Category = ElementCategory.FlowControl, Kind = CompletionElementKind.LandingNipple, TopDepthMeters = 2132, BottomDepthMeters = 2140, OuterDiameterInches = 4.1, InnerDiameterInches = 2.81, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
            new() { Name = "Upper Zone 1 Perforations", Description = "Selective upper pay perforations (1,975–2,035 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 1975, BottomDepthMeters = 2035, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#F97316", DefaultColorHex = "#F97316" },
            new() { Name = "Lower Zone 2 Perforations", Description = "Lower pay perforations (2,150–2,205 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 2150, BottomDepthMeters = 2205, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#FB7185", DefaultColorHex = "#FB7185" },
            new() { Name = "Upper Pay Zone", Description = "Upper carbonate reservoir interval (1,970–2,045 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 1970, BottomDepthMeters = 2045, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#D97706", DefaultColorHex = "#D97706", Opacity = 0.45, CutawayEligible = true },
            new() { Name = "Lower Pay Zone", Description = "Lower carbonate reservoir interval (2,145–2,215 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 2145, BottomDepthMeters = 2215, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#9A3412", DefaultColorHex = "#9A3412", Opacity = 0.45, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateKorMorGasCondensate() => new()
    {
        Id = "kormor-gas-condensate",
        Reservoir = new() { RockType = ReservoirRockType.FracturedCarbonate, PorosityPercent = 16.0, PermeabilityMd = 95.0, ViscosityCp = 0.03, TotalCompressibilityMicroPsi = 180.0, ReservoirPressurePsi = 3600, FlowingBhpPsi = 2700, DiffusivityTimeHours = 12 },
        Name = "High-Pressure Gas-Condensate (with SCSSV)",
        ShortTitle = "06. Gas-Condensate (Kor Mor)",
        FieldName = "Kor Mor / Chemchemal Gas Fields",
        RegionTag = "Kirkuk–Sulaymaniyah Corridor",
        FormationSummary = "Cenozoic Jeribe–Euphrates–Kirkuk Carbonate (57° API Condensate + Gas)",
        Description = "High-deliverability gas-condensate completion modeled after Kor Mor & Chemchemal, featuring large-bore 4-1/2\" CRA tubing, Surface-Controlled Subsurface Safety Valve (SCSSV), and high-pressure seal-bore packer.",
        EngineeringNotes = "• Kor Mor has produced >415 bcf gas + 18 MMBO of 57° API condensate from Cenozoic Jeribe–Euphrates–Kirkuk carbonates.\n• 4-1/2\" OD (3.958\" ID) big-bore tubing minimizes erosional velocity and friction drop at high gas rates.\n• Surface-Controlled Subsurface Safety Valve (SCSSV) at 180 m provides automatic fail-safe shut-in.",
        ReferenceCitation = "Mackertich & Samarrai (2015), GeoArabia 20(2), Table 2 & Table 3 (Kor Mor & Chemchemal).",
        TotalDepthMeters = 1950,
        ReservoirTopMeters = 1790,
        ReservoirBottomMeters = 1910,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "High-Pressure Gas Tree (10,000 psi)", Description = "API 6A gas-condensate tree with dual hydraulic wing valves", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -45, BottomDepthMeters = 0, OuterDiameterInches = 19.0, InnerDiameterInches = 4.5, ColorHex = "#DC2626", DefaultColorHex = "#DC2626" },
            new() { Name = "Surface Casing (13-3/8\")", Description = "13-3/8\" surface casing to 300 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.SurfaceCasing, TopDepthMeters = 0, BottomDepthMeters = 300, OuterDiameterInches = 13.375, InnerDiameterInches = 12.415, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" gas-tight casing to 1,420 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1420, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#64748B", DefaultColorHex = "#64748B", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" premium gas-tight thread casing to 1,940 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 1940, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Gas-Tight Cement Sheath", Description = "Anti-gas-migration latex cement sheath", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 1940, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Big-Bore Gas Tubing (4-1/2\" / 3.958\" ID)", Description = "13Cr corrosion-resistant high-rate gas tubing (0–1,775 m)", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 1775, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "SCSSV (Subsurface Safety Valve)", Description = "Tubing-retrievable fail-safe flapper valve at 180 m", Category = ElementCategory.FlowControl, Kind = CompletionElementKind.SubsurfaceSafetyValve, TopDepthMeters = 172, BottomDepthMeters = 192, OuterDiameterInches = 5.4, InnerDiameterInches = 3.8, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Permanent Seal-Bore Packer", Description = "High-pressure HPHT gas-tight permanent packer at 1,750 m", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 1742, BottomDepthMeters = 1762, OuterDiameterInches = 6.1, InnerDiameterInches = 4.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Gas-Condensate Perforations", Description = "Underbalanced TCP perforations (1,800–1,900 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 1800, BottomDepthMeters = 1900, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
            new() { Name = "Jeribe–Euphrates Gas Reservoir", Description = "High-pressure gas & 57° API condensate carbonate (1,790–1,910 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 1790, BottomDepthMeters = 1910, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#0EA5E9", DefaultColorHex = "#0EA5E9", Opacity = 0.42, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateTawkeHorizontalFractured() => new()
    {
        Id = "tawke-horizontal-fractured",
        Reservoir = new() { RockType = ReservoirRockType.TightCarbonate, PorosityPercent = 8.0, PermeabilityMd = 1200.0, ViscosityCp = 1.6, TotalCompressibilityMicroPsi = 12.0, ReservoirPressurePsi = 2150, FlowingBhpPsi = 1750, DiffusivityTimeHours = 18 },
        Name = "Extended-Reach Horizontal Fractured Carbonate",
        ShortTitle = "07. Horizontal (Tawke/Taq Taq)",
        FieldName = "Tawke & Taq Taq Fields",
        RegionTag = "Northern Iraq (KRG)",
        FormationSummary = "Cretaceous Shiranish / Kometan / Qamchuqa Fracture Corridors",
        Description = "Extended-reach horizontal barefoot/perforated-liner completion modeled after Tawke-21/23 (800–980 m lateral intersecting 7–8 high-permeability fracture corridors, producing 25,000–32,500 bopd).",
        EngineeringNotes = "• Tawke-23 flowed 32,500 bopd from a 900 m horizontal lateral in Cretaceous fractured carbonates.\n• Taq Taq Cretaceous Shiranish/Kometan matrix porosity ~3%, fracture permeability 200–10,000 mD (48° API).\n• Uses 5-1/2\" (or 4-1/2\") large-bore production tubing to handle massive flow rates without choking.",
        ReferenceCitation = "Mackertich & Samarrai (2015), GeoArabia 20(2), pp. 201, 214–216 (Tawke-21/23 & Taq Taq).",
        TotalDepthMeters = 2350,
        ReservoirTopMeters = 1320,
        ReservoirBottomMeters = 1440,
        IsHorizontal = true,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Trajectory =
        [
            new(0, 0, 0),
            new(950, 950, 0),
            new(1150, 1130, 82),
            new(1310, 1260, 210),
            new(1450, 1365, 360),
            new(2350, 1365, 1260)
        ],
        Elements =
        [
            new() { Name = "High-Rate Christmas Tree", Description = "Large-bore 5\" surface tree for >25,000 bopd flow", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -45, BottomDepthMeters = 0, OuterDiameterInches = 20.0, InnerDiameterInches = 5.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" casing set at top of Shiranish Formation (1,150 m MD)", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1150, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" casing landed at horizontal heel (1,450 m MD)", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 1450, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Cemented casing across build section", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 1450, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.8, CutawayEligible = true },
            new() { Name = "High-Rate Tubing (4-1/2\" / 3.958\" ID)", Description = "Large-bore 4-1/2\" production tubing minimizing friction drop", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 1390, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Production Packer", Description = "7\" × 4-1/2\" high-rate packer at 1,375 m MD", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 1368, BottomDepthMeters = 1384, OuterDiameterInches = 6.1, InnerDiameterInches = 4.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Pre-Perforated Liner (4-1/2\")", Description = "900 m horizontal liner across Cretaceous fracture corridors (1,450–2,350 m MD)", Category = ElementCategory.Liner, Kind = CompletionElementKind.SlottedLiner, TopDepthMeters = 1410, BottomDepthMeters = 2350, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "Cretaceous Fractured Carbonate", Description = "Shiranish / Kometan / Qamchuqa fracture network (900 m lateral)", Category = ElementCategory.Formation, Kind = CompletionElementKind.OpenHolePayZone, TopDepthMeters = 1450, BottomDepthMeters = 2350, OuterDiameterInches = 21.0, InnerDiameterInches = 6.125, ColorHex = "#D97706", DefaultColorHex = "#D97706", Opacity = 0.42, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateRumailaEspArtificialLift() => new()
    {
        Id = "rumaila-esp",
        Reservoir = new() { RockType = ReservoirRockType.VuggyDolomite, PorosityPercent = 21.0, PermeabilityMd = 310.0, ViscosityCp = 1.8, TotalCompressibilityMicroPsi = 16.0, ReservoirPressurePsi = 2650, FlowingBhpPsi = 1600, DiffusivityTimeHours = 24 },
        Name = "Artificial Lift — ESP Completion",
        ShortTitle = "08. ESP Lift (Rumaila/Atrush)",
        FieldName = "Rumaila / Atrush / Mature Iraqi Fields",
        RegionTag = "Basra & Northern Iraq",
        FormationSummary = "Mishrif Carbonate / Jurassic Fractured Heavy-Medium Oil",
        Description = "High-rate Electrical Submersible Pump (ESP) artificial-lift completion widely deployed across Rumaila's ESP Ring Main network and Atrush medium/heavy-oil carbonate wells.",
        EngineeringNotes = "• Bottom-to-top ESP stack: Downhole Sensor → 3-Phase Induction Motor → Seal/Protector → Gas Separator/Intake → Multi-Stage Centrifugal Pump.\n• Armored flat 3-conductor power cable banded to 3-1/2\" production tubing passes through a feed-through packer.\n• Sustains high liquid rates (4,000–15,000+ bbl/d) in mature declining-pressure Iraqi reservoirs.",
        ReferenceCitation = "Rumaila Operating Organization (2024), ESP Ring Main Phase 2; Mackertich & Samarrai (2015), Atrush-3 ESP DST.",
        TotalDepthMeters = 2460,
        ReservoirTopMeters = 2350,
        ReservoirBottomMeters = 2430,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "ESP Wellhead & Junction Box", Description = "Surface tree with electric feed-through & VSD junction box", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -45, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" intermediate casing to 1,600 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1600, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" production casing cemented to 2,450 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 2450, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Annular cement behind 7\" production casing", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 2450, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Production Tubing (3-1/2\")", Description = "3-1/2\" production tubing carrying pumped fluid to surface", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 2145, OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Armored ESP Power Cable", Description = "High-temp 3-phase power cable banded along tubing", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.EspPowerCable, TopDepthMeters = 0, BottomDepthMeters = 2210, OuterDiameterInches = 0.85, InnerDiameterInches = 0.0, RadialOffsetInches = 2.25, RadialOffsetAngleDeg = 45, ColorHex = "#FACC15", DefaultColorHex = "#FACC15" },
            new() { Name = "ESP Feed-Through Packer", Description = "7\" hydraulic packer with electrical penetrator at 2,100 m", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 2092, BottomDepthMeters = 2110, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Multi-Stage Centrifugal Pump", Description = "ESP multi-stage pump boosting bottomhole lift pressure (2,145–2,185 m)", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.EspPump, TopDepthMeters = 2145, BottomDepthMeters = 2185, OuterDiameterInches = 4.6, InnerDiameterInches = 0.0, ColorHex = "#3B82F6", DefaultColorHex = "#3B82F6" },
            new() { Name = "Gas Separator / Pump Intake", Description = "Rotary gas separator preventing pump gas-lock (2,185–2,202 m)", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.EspGasSeparator, TopDepthMeters = 2185, BottomDepthMeters = 2202, OuterDiameterInches = 4.6, InnerDiameterInches = 0.0, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "Seal / Motor Protector", Description = "Equalizes pressure & blocks well fluid from motor oil (2,202–2,218 m)", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.EspSeal, TopDepthMeters = 2202, BottomDepthMeters = 2218, OuterDiameterInches = 4.6, InnerDiameterInches = 0.0, ColorHex = "#8B5CF6", DefaultColorHex = "#8B5CF6" },
            new() { Name = "ESP Submersible Motor", Description = "3-phase oil-filled induction motor cooled by rising crude (2,218–2,255 m)", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.EspMotor, TopDepthMeters = 2218, BottomDepthMeters = 2255, OuterDiameterInches = 4.8, InnerDiameterInches = 0.0, ColorHex = "#EC4899", DefaultColorHex = "#EC4899" },
            new() { Name = "Downhole P/T Sensor", Description = "Real-time intake/discharge pressure & motor temp gauge", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.DownholeSensor, TopDepthMeters = 2255, BottomDepthMeters = 2266, OuterDiameterInches = 3.6, InnerDiameterInches = 0.0, ColorHex = "#22C55E", DefaultColorHex = "#22C55E" },
            new() { Name = "Perforated Interval", Description = "Cased & perforated producing zone (2,360–2,420 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 2360, BottomDepthMeters = 2420, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#F97316", DefaultColorHex = "#F97316" },
            new() { Name = "Mishrif / Carbonate Pay Zone", Description = "Target oil reservoir feeding ESP intake (2,350–2,430 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 2350, BottomDepthMeters = 2430, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#B45309", DefaultColorHex = "#B45309", Opacity = 0.45, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateGasLiftCompletion() => new()
    {
        Id = "iraq-gas-lift",
        Reservoir = new() { RockType = ReservoirRockType.ShalySandstone, PorosityPercent = 20.5, PermeabilityMd = 160.0, ViscosityCp = 1.9, TotalCompressibilityMicroPsi = 18.0, ReservoirPressurePsi = 2200, FlowingBhpPsi = 1350, DiffusivityTimeHours = 24 },
        Name = "Artificial Lift — Continuous Gas-Lift (SPMs)",
        ShortTitle = "09. Gas-Lift (Kirkuk/Zubair)",
        FieldName = "Kirkuk Mature Wells / Zubair / Halfaya",
        RegionTag = "Kirkuk & Southern Iraq",
        FormationSummary = "High-GOR / High-Water-Cut Mature Oil Wells",
        Description = "Continuous gas-lift completion using wireline-retrievable Gas-Lift Valves seated inside Side-Pocket Mandrels (SPMs) to inject high-pressure lift gas from the casing annulus into the tubing, reducing hydrostatic head.",
        EngineeringNotes = "• Unloading Side-Pocket Mandrels spaced at 650 m, 1,180 m, and operating valve at 1,680 m.\n• Ideal where associated gas is available (e.g., Kirkuk NGC gas network) and where high GOR or sand makes ESPs prone to gas-locking/wear.\n• Production packer at 1,790 m seals the annulus below the operating valve.",
        ReferenceCitation = "Production Engineering Artificial Lift Curriculum; University of Kirkuk / NOC Gas-Lift Practice.",
        TotalDepthMeters = 1980,
        ReservoirTopMeters = 1840,
        ReservoirBottomMeters = 1940,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "Gas-Lift Christmas Tree", Description = "Wellhead with casing-annulus lift-gas injection wing valve", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -40, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" casing to 1,250 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1250, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" production casing forming lift-gas annulus (0–1,970 m)", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 1970, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Primary annular cement sheath", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 1970, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Production Tubing (3-1/2\")", Description = "3-1/2\" tubing carrying aerated oil/gas mixture to surface", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 1820, OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Gas-Lift Mandrel #1 (Unloading)", Description = "Side-Pocket Mandrel (SPM) with IPO unloading valve at 650 m", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.GasLiftMandrel, TopDepthMeters = 640, BottomDepthMeters = 660, OuterDiameterInches = 5.1, InnerDiameterInches = 2.99, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
            new() { Name = "Gas-Lift Mandrel #2 (Unloading)", Description = "Side-Pocket Mandrel (SPM) with IPO unloading valve at 1,180 m", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.GasLiftMandrel, TopDepthMeters = 1170, BottomDepthMeters = 1190, OuterDiameterInches = 5.1, InnerDiameterInches = 2.99, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
            new() { Name = "Gas-Lift Mandrel #3 (Operating Valve)", Description = "Operating Side-Pocket Mandrel injecting continuous lift gas at 1,680 m", Category = ElementCategory.ArtificialLift, Kind = CompletionElementKind.GasLiftMandrel, TopDepthMeters = 1670, BottomDepthMeters = 1690, OuterDiameterInches = 5.2, InnerDiameterInches = 2.99, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "Production Packer", Description = "7\" × 3-1/2\" packer isolating high-pressure lift gas at 1,790 m", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 1782, BottomDepthMeters = 1798, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Perforated Pay Interval", Description = "Cased & perforated mature oil interval (1,850–1,930 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 1850, BottomDepthMeters = 1930, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#F97316", DefaultColorHex = "#F97316" },
            new() { Name = "Mature Oil Reservoir", Description = "Declining-pressure carbonate/sandstone pay (1,840–1,940 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 1840, BottomDepthMeters = 1940, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#B45309", DefaultColorHex = "#B45309", Opacity = 0.45, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateWaterInjectionGre() => new()
    {
        Id = "iraq-water-injection",
        Reservoir = new() { RockType = ReservoirRockType.VuggyDolomite, PorosityPercent = 21.5, PermeabilityMd = 290.0, ViscosityCp = 0.65, TotalCompressibilityMicroPsi = 11.0, ReservoirPressurePsi = 2500, FlowingBhpPsi = 3400, DiffusivityTimeHours = 36 },
        Name = "Water Injection Completion (GRE-Lined Tubing)",
        ShortTitle = "10. Water Injection (GRE)",
        FieldName = "Kirkuk (Baba/Avanah) & Rumaila Mishrif Waterflood",
        RegionTag = "Kirkuk & Basra, Iraq",
        FormationSummary = "Pressure-Maintenance Waterflood Injection Zone",
        Description = "High-rate water injection completion using Glass-Reinforced Epoxy (GRE)-lined corrosion-resistant tubing and high-differential injection packer to maintain reservoir pressure in mature Iraqi oilfields.",
        EngineeringNotes = "• GRE-lined tubing prevents CO₂/O₂ corrosion and scale buildup from injection water.\n• High-differential injection packer isolates the Tubing-Casing Annulus (TCA) for continuous well-integrity pressure monitoring.\n• Flow direction is downward from surface injection tree into perforated aquifer/flank interval.",
        ReferenceCitation = "Material Selection for Water Injection System for a Giant Oil Field, Iraq; Rumaila Mishrif Waterflood Management.",
        TotalDepthMeters = 2410,
        ReservoirTopMeters = 2275,
        ReservoirBottomMeters = 2370,
        FlowDirection = FlowDirectionMode.InjectionDownward,
        Elements =
        [
            new() { Name = "Water Injection Tree", Description = "High-pressure surface injection tree & flowmeter", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -45, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.5, ColorHex = "#0284C7", DefaultColorHex = "#0284C7" },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" intermediate casing to 1,650 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1650, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" cemented injection casing to 2,400 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 2400, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Acid/water-resistant annular cement sheath", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 2400, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "GRE-Lined Injection Tubing (4-1/2\")", Description = "Corrosion-resistant GRE-lined tubing (0–2,245 m)", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 2245, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#0EA5E9", DefaultColorHex = "#0EA5E9" },
            new() { Name = "Injection Packer", Description = "High-differential hydraulic injection packer at 2,220 m", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 2212, BottomDepthMeters = 2230, OuterDiameterInches = 6.1, InnerDiameterInches = 4.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Profile Landing Nipple", Description = "Wireline nipple for injection profile plugs/gauges", Category = ElementCategory.FlowControl, Kind = CompletionElementKind.LandingNipple, TopDepthMeters = 2236, BottomDepthMeters = 2245, OuterDiameterInches = 4.8, InnerDiameterInches = 3.6, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "Injection Perforations", Description = "High-shot-density injection perforations (2,285–2,360 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 2285, BottomDepthMeters = 2360, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
            new() { Name = "Target Waterflood Zone", Description = "Flank/aquifer carbonate interval receiving injection water", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 2275, BottomDepthMeters = 2370, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#0369A1", DefaultColorHex = "#0369A1", Opacity = 0.45, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateZubairNahrUmrSandControl() => new()
    {
        Id = "zubair-sand-control",
        Reservoir = new() { RockType = ReservoirRockType.UnconsolidatedSandstone, PorosityPercent = 26.0, PermeabilityMd = 480.0, ViscosityCp = 1.5, TotalCompressibilityMicroPsi = 20.0, ReservoirPressurePsi = 3250, FlowingBhpPsi = 2450, DiffusivityTimeHours = 24 },
        Name = "Sand Control — Wire-Wrapped Screen & Gravel Pack",
        ShortTitle = "11. Sand Control (Nahr Umr)",
        FieldName = "Zubair / Subba / South Rumaila",
        RegionTag = "Southern Iraq (Basra)",
        FormationSummary = "Albian Nahr Umr & Lower Cretaceous Zubair Unconsolidated Sandstones",
        Description = "Cased-hole gravel-pack and wire-wrapped screen completion engineered for poorly consolidated Cretaceous Nahr Umr / Zubair clastic sandstones prone to sand production.",
        EngineeringNotes = "• Nahr Umr Zone C sandstone (2,529–2,565 m) exhibits low UCS and sand failure near 2,531 m under high drawdown.\n• 20/40 mesh gravel pack placed in the screen-casing annulus and perforation tunnels retains formation sand.\n• Sump packer anchors the screen assembly; gravel-pack packer + crossover tool isolates the upper wellbore.",
        ReferenceCitation = "Nahr Umr Sand Management Case Study (JPRS 2025, Vol. 15 No. 1); Zubair Nahr Umr Stratigraphy (IJS 2023).",
        TotalDepthMeters = 2630,
        ReservoirTopMeters = 2520,
        ReservoirBottomMeters = 2580,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "Christmas Tree / Wellhead", Description = "Surface production tree with sand detector & choke", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -45, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" casing isolating upper shale/limestone sections (1,900 m)", Category = ElementCategory.Casing, Kind = CompletionElementKind.IntermediateCasing, TopDepthMeters = 0, BottomDepthMeters = 1900, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Production Casing (7\")", Description = "7\" production casing cemented to 2,620 m", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 2620, OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
            new() { Name = "Cement Sheath", Description = "Primary cement sheath behind 7\" casing", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 2620, OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Production Tubing (3-1/2\")", Description = "3-1/2\" production tubing stung into gravel-pack packer", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 0, BottomDepthMeters = 2480, OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
            new() { Name = "Gravel-Pack Packer & Crossover", Description = "7\" gravel-pack packer at 2,475 m with circulating crossover", Category = ElementCategory.Packer, Kind = CompletionElementKind.ProductionPacker, TopDepthMeters = 2470, BottomDepthMeters = 2488, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
            new() { Name = "Blank Pipe (Reserve Gravel)", Description = "3-1/2\" blank pipe providing gravel reserve above screen (2,488–2,524 m)", Category = ElementCategory.Tubing, Kind = CompletionElementKind.ProductionTubing, TopDepthMeters = 2488, BottomDepthMeters = 2524, OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#EAB308", DefaultColorHex = "#EAB308" },
            new() { Name = "Wire-Wrapped Sand Screen", Description = "12-gauge stainless wire-wrapped sand screen (2,524–2,570 m)", Category = ElementCategory.SandControl, Kind = CompletionElementKind.WireWrappedScreen, TopDepthMeters = 2524, BottomDepthMeters = 2570, OuterDiameterInches = 4.2, InnerDiameterInches = 3.0, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
            new() { Name = "20/40 Annular Gravel Pack", Description = "Calibrated quartz gravel pack filling screen-casing annulus (2,510–2,575 m)", Category = ElementCategory.SandControl, Kind = CompletionElementKind.GravelPack, TopDepthMeters = 2510, BottomDepthMeters = 2575, OuterDiameterInches = 6.15, InnerDiameterInches = 4.2, ColorHex = "#FDE047", DefaultColorHex = "#FDE047", Opacity = 0.72, CutawayEligible = true },
            new() { Name = "Sump Packer", Description = "Bottom anchor packer sealing sump below screen (2,575 m)", Category = ElementCategory.Packer, Kind = CompletionElementKind.SumpPacker, TopDepthMeters = 2574, BottomDepthMeters = 2588, OuterDiameterInches = 6.1, InnerDiameterInches = 0.0, ColorHex = "#059669", DefaultColorHex = "#059669" },
            new() { Name = "Nahr Umr Perforations", Description = "Big-hole gravel-pack perforations (2,529–2,565 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 2529, BottomDepthMeters = 2565, OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#F97316", DefaultColorHex = "#F97316" },
            new() { Name = "Nahr Umr Unconsolidated Sandstone", Description = "Poorly consolidated Albian sandstone pay (2,520–2,580 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 2520, BottomDepthMeters = 2580, OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#CA8A04", DefaultColorHex = "#CA8A04", Opacity = 0.45, CutawayEligible = true }
        ]
    };

    private static CompletionPreset CreateMonoboreSlimHole() => new()
    {
        Id = "iraq-monobore-slimhole",
        Reservoir = new() { RockType = ReservoirRockType.ShalySandstone, PorosityPercent = 17.5, PermeabilityMd = 65.0, ViscosityCp = 1.7, TotalCompressibilityMicroPsi = 15.0, ReservoirPressurePsi = 1550, FlowingBhpPsi = 1050, DiffusivityTimeHours = 24 },
        Name = "Tubingless / Slim-Hole Monobore Completion",
        ShortTitle = "12. Monobore Slim-Hole",
        FieldName = "Shallow Kirkuk Flank / Cost-Optimized Iraqi Wells",
        RegionTag = "Iraq (Low-CAPEX Development)",
        FormationSummary = "Low-Pressure Shallow Carbonate / Clastic Pay (~1,150 m)",
        Description = "Cost-optimized slim-hole tubingless (monobore) completion where cemented 4-1/2\" production casing serves directly as the production conduit—eliminating inner tubing and packer costs for marginal or shallow Iraqi reservoirs.",
        EngineeringNotes = "• Slim-hole drilling & tubingless monobore design substantially lowers rig time, steel tonnage, and CAPEX.\n• Uniform 3.958\" ID from surface to TD simplifies slickline/coiled-tubing intervention.\n• Best suited for sweet, low-to-moderate pressure reservoirs with minimal corrosion risk.",
        ReferenceCitation = "Optimization of Drilling Well Design: A Review (IJCPE 2022, University of Baghdad).",
        TotalDepthMeters = 1220,
        ReservoirTopMeters = 1090,
        ReservoirBottomMeters = 1190,
        FlowDirection = FlowDirectionMode.ProductionUpward,
        Elements =
        [
            new() { Name = "Compact Monobore Wellhead", Description = "Slim-hole surface tree mounted directly on 4-1/2\" casing", Category = ElementCategory.Wellhead, Kind = CompletionElementKind.ChristmasTree, TopDepthMeters = -30, BottomDepthMeters = 0, OuterDiameterInches = 14.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
            new() { Name = "Surface Casing (9-5/8\")", Description = "9-5/8\" surface casing protecting shallow aquifers (220 m)", Category = ElementCategory.Casing, Kind = CompletionElementKind.SurfaceCasing, TopDepthMeters = 0, BottomDepthMeters = 220, OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
            new() { Name = "Monobore Production String (4-1/2\")", Description = "4-1/2\" cemented casing acting directly as production conduit (0–1,210 m)", Category = ElementCategory.Casing, Kind = CompletionElementKind.ProductionCasing, TopDepthMeters = 0, BottomDepthMeters = 1210, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B", CutawayEligible = true },
            new() { Name = "Full-Column Cement Sheath", Description = "Full surface-to-TD cement sheath behind 4-1/2\" monobore string", Category = ElementCategory.Cement, Kind = CompletionElementKind.CementSheath, TopDepthMeters = 0, BottomDepthMeters = 1210, OuterDiameterInches = 6.25, InnerDiameterInches = 4.5, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
            new() { Name = "Monobore Perforations", Description = "Through-casing perforations across pay zone (1,100–1,180 m)", Category = ElementCategory.Perforation, Kind = CompletionElementKind.PerforationZone, TopDepthMeters = 1100, BottomDepthMeters = 1180, OuterDiameterInches = 13.0, InnerDiameterInches = 4.5, ColorHex = "#F97316", DefaultColorHex = "#F97316" },
            new() { Name = "Shallow Pay Formation", Description = "Sweet moderate-pressure pay zone (1,090–1,190 m)", Category = ElementCategory.Formation, Kind = CompletionElementKind.ReservoirRock, TopDepthMeters = 1090, BottomDepthMeters = 1190, OuterDiameterInches = 20.0, InnerDiameterInches = 6.25, ColorHex = "#D97706", DefaultColorHex = "#D97706", Opacity = 0.45, CutawayEligible = true }
        ]
    };
}
