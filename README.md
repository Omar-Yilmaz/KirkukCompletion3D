# Kirkuk 3D Well Completion & Diffusivity Studio v2.0 (.NET 8 WPF)

Full-featured 3D Wellbore Completion Visualizer, Reservoir Rock/Diffusivity Simulator, and Custom Completion Designer built for the **Department of Petroleum Engineering, College of Engineering — University of Kirkuk**.

- **Presented to:** Dr. Faaiz Hadi
- **Developers:** Bilal Rabah Sulaiman & Omar Yilmaz
- **Students:** Yara Ahmed, Tasneem Alhadidy, Salawat Ayad, and Mohammed

## What's New in v2.0 Ultimate Edition
1. **Dynamic Producing Rock & Petrophysics (`Rock & Diffusivity` Tab):** Select rock type (`FracturedCarbonate`, `VuggyDolomite`, `UnconsolidatedSandstone`, `TightCarbonate`, `ShalySandstone`) and adjust **Porosity (φ %)** & **Permeability (k mD)** to procedurally regenerate the 3D reservoir rock texture, pores/vugs, and glowing 3D fracture fins in real time.
2. **Hydraulic Diffusivity (η) & 3D Pressure Wave:** Computes live hydraulic diffusivity (`η = 0.0002637·k / (φ·μ·c_t)`), Radius of Investigation (`r_i(t)`), live **2D Radial Pressure Drawdown Curve `P(r)`**, and animated **3D concentric pressure-wave isobar rings** around the pay zone.
3. **Click-to-Select in 3D + Exploded View + 360° Turntable:** Click any casing, packer, tubing, or ESP in 3D to highlight and edit it; slide **Explode (0–100%)** to pull nested strings apart; toggle **360° Spin** for classroom presentation.
4. **Synced 2D + 3D Split-View Schematic:** Live depth-aligned 2D engineering cross-section synced with colors, visibility, and depth edits.
5. **Live Engineering Telemetry Bar & CSV Tally Export:** Displays `η`, `r_i(t)`, estimated Productivity Index (`J`), Tubing/Annular Capacities (`bbl`), and Bottomhole Temperature (`°C`), plus one-click **4K Branded PNG** and **Excel CSV Tally** export.

## Quick Start (Windows PowerShell)
```powershell
dotnet restore; dotnet test; dotnet run --project .\src\KirkukCompletion3D.App
```

## Verified Technical Sources (PDFs & Websites)
1. Altaher, A.Z., Hamoudi, M.R., Abdul-Majeed, G.H. & Almahdawi, F.H. (2024). *Enhancing Oil Production Rate by Well Type Conversion in an Iraqi Field (Khurmala, Kirkuk).* Iraqi Geological Journal, 57(2A), 249–266. https://igj-iraq.org/igj/index.php/igj/article/download/2371/2016/26881
2. Amin, N.S. & Alhaleem, A.A. (2018). *Analysis of Stuck Pipe Incidents in Khabaz Field (Well Khabaz-34, NOC Kirkuk).* IJCPE, 19(4), 47–53. https://www.ijcpe.uobaghdad.edu.iq/index.php/ijcpe/article/download/508/513/959
3. Mackertich, D.S. & Samarrai, A.I. (2015). *History of Hydrocarbon Exploration in the Kurdistan Region of Iraq.* GeoArabia, 20(2), 181–220. https://pubs.geoscienceworld.org/gpl/geoarabia/article/20/2/181/567029/History-of-hydrocarbon-exploration-in-the
4. Rumaila Operating Organization (2024). *ESP Ring Main Phase 2.* https://rumaila.iq/english_news/esp-ring-main-second-phase-complete/
5. Nahr Umr Formation Sand Management Case Study, Southern Iraq (JPRS, 2025). https://iasj.mohesr.gov.iq/journals/uploads/2025/03/25/872042bae33a2deaab6bb11453b06f7f.pdf
6. Optimization of Drilling Well Design: A Review (IJCPE, 2022). https://ijcpe.uobaghdad.edu.iq/index.php/ijcpe/article/download/907/817/3354
7. Well Test Analysis of Naturally Fractured Reservoirs — Hydraulic Diffusivity (OnePetro / SPE). https://onepetro.org/FE/article/2/03/239/73689/Well-Test-Analysis-of-Naturally-Fractured

---

## License

Licensed under the [MIT License](./LICENSE).
