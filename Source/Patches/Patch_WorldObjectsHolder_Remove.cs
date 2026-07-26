using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace DiplomacyBattleRemnants.Patches;

/// <summary>
/// Точка хука DD: MapParentNPCArena снимается с мира после isCombatEnded
/// (победа атакующего/защитника или таймаут автобоя). На освободившемся тайле — remnant.
/// </summary>
[HarmonyPatch(typeof(WorldObjectsHolder), nameof(WorldObjectsHolder.Remove))]
public static class Patch_WorldObjectsHolder_Remove
{
	public static void Postfix(WorldObject o)
	{
		if (!DdRuntime.IsFinishedArena(o))
		{
			return;
		}

		RemnantSpawner.TrySpawnFromFinishedArena(o);
	}
}
