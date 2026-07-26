using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace DiplomacyBattleRemnants.Patches;

/// <summary>
/// Fallback: конец боя OnAttackerWin / OnDefenderWin → очередь; WorldComponent дожимает,
/// если Remove-хук не успел (тайл ещё занят ареной).
/// </summary>
[HarmonyPatch]
public static class Patch_MapParentNPCArena_BattleEnd
{
	internal static readonly Queue<PendingRemnant> Pending = new();

	internal struct PendingRemnant
	{
		public PlanetTile Tile;
		public string? Attacker;
		public string? Defender;
		public int TickQueued;
	}

	static IEnumerable<MethodBase> TargetMethods()
	{
		if (!DdRuntime.TryResolveArenaType(out var arenaType) || arenaType == null)
		{
			yield break;
		}

		foreach (var name in new[] { "OnAttackerWin", "OnDefenderWin" })
		{
			var m = AccessTools.Method(arenaType, name);
			if (m != null)
			{
				yield return m;
			}
		}
	}

	public static void Postfix(object __instance)
	{
		if (__instance is not WorldObject wo || !wo.Tile.Valid)
		{
			return;
		}

		DdRuntime.TryReadArenaFactions(wo, out var attacker, out var defender);
		Pending.Enqueue(new PendingRemnant
		{
			Tile = wo.Tile,
			Attacker = attacker?.Name,
			Defender = defender?.Name,
			TickQueued = Find.TickManager.TicksGame,
		});
	}
}
