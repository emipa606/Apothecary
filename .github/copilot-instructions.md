# GitHub Copilot Instructions for Apothecary (Continued) RimWorld Mod

## Mod Overview and Purpose

**Apothecary (Continued)** is an herbal remedies mod that brings medieval and neolithic era medicine to RimWorld. It offers a variety of medicinal preparations and remedies suitable for earlier technological epochs. This mod can be used independently or alongside other mods that limit gameplay to earlier time periods or fit a "fantasy" theme. It provides a realistic take on herbal medicine and integrates with several other popular RimWorld mods.

## Key Features and Systems

- **Herbal Remedies**: Offers a broad range of medicinal preparations for various illnesses and conditions.
- **Research Tree**: Includes several research projects focusing on herbal medicine.
- **Mod Options**: Allows users to customize the use of bandages and the base cost of research projects.
- **Compatibility**: Works with numerous other RimWorld mods to enhance gameplay realism and functionality.
- **Mid-Game Compatibility**: Can be loaded and removed mid-save game.

## Coding Patterns and Conventions

- **Namespace**: Use `Apothecary` or `AY` as the primary namespace.
- **File Organization**: Group related classes and files into logical directories, such as `Source/Apothecary/Utilities`, `Source/Apothecary/Defs`, etc.
- **Naming Conventions**: Use PascalCase for class names and camelCase for method names.
- **Comments and Documentation**: Write clear and concise comments, especially for public methods and complex logic.
- **Error Handling**: Implement robust error handling and logging for debugging.

## XML Integration

Apothecary heavily relies on XML files for defining game objects, such as buildings, items, and recipes. Here are some key XML files and their purposes:

- **Defs_AYApothecaryTable.xml**: Defines the Apothecary Table building, including work givers and stat definitions.
- **Defs_AYBuildingBase.xml**: Contains base definitions for various buildings used in the mod.
- **Defs_AYHerbBox.xml**: Defines the Herb Box building.
- **Defs_AYBrazier.xml**: Defines the Brazier building.
- **Defs_AYPotashBarrel.xml**: Defines the Potash Barrel building.

### Example XML Definition

xml
<ThingDef>
  <defName>ApothecaryTable</defName>
  <label>Apothecary Table</label>
  <description>A table used for making herbal remedies.</description>
  <category>Building</category>
  <statBases>
    <WorkToMake>100</WorkToMake>
    <MarketValue>50</MarketValue>
  </statBases>
  <workTags>
    <WorkTags>Medical</WorkTags>
  </workTags>
</ThingDef>


## Harmony Patching

Apothecary uses Harmony for patching existing RimWorld game code. Harmony is a powerful tool for modders to modify game behavior without editing the original source code.

### Example Harmony Patch

csharp
using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace Apothecary
{
    [HarmonyPatch(typeof(Pawn_Medical), nameof(Pawn_Medical.TendToInjuries))]
    public static class Pawn_Medical_TendToInjuries_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(Pawn_Medical __instance)
        {
            // Custom logic for tending to injuries
            Log.Message("Apothecary patch applied: Tending to injuries with custom logic.");
        }
    }
}


## Suggestions for Copilot

1. **Useful Templates**: Provide XML templates for defining new game objects, such as buildings, items, and recipes.
2. **Harmony Patch Examples**: Include examples of Harmony patches for common modding tasks, such as modifying game behavior or adding new features.
3. **Coding Standards**: Reference coding standards and conventions used in Apothecary to ensure consistency.
4. **Common Utilities**: Provide utility classes and methods commonly used in Apothecary, such as for handling filth, curing diseases, and adding hediffs.
5. **Integration with Other Mods**: Suggest how to integrate Apothecary with popular RimWorld mods, such as Medical Supplements, Diseases Overhauled, and Seeds Please.

By following these guidelines, modders can contribute effectively to the Apothecary (Continued) project and enhance the mod's functionality and compatibility with other RimWorld mods.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

