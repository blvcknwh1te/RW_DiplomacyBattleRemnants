using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace DiplomacyBattleRemnants;

/// <summary>
/// Soft-bind к Dynamic Diplomacy без hard-ref на DLL.
/// </summary>
public static class DdRuntime
{
	public const string ArenaTypeName = "DynamicDiplomacy.MapParentNPCArena";

	private static Type? _arenaType;
	private static FieldInfo? _isCombatEnded;
	private static FieldInfo? _attackerFaction;
	private static FieldInfo? _defenderFaction;
	private static bool _resolved;

	public static bool IsActive =>
		ModLister.GetActiveModWithIdentifier(DiplomacyBattleRemnantsMod.DdPackageId, true) != null;

	public static bool TryResolveArenaType(out Type? arenaType)
	{
		EnsureResolved();
		arenaType = _arenaType;
		return _arenaType != null;
	}

	public static bool IsFinishedArena(WorldObject? o)
	{
		if (o == null)
		{
			return false;
		}

		EnsureResolved();
		if (_arenaType == null || !_arenaType.IsInstanceOfType(o) || _isCombatEnded == null)
		{
			return false;
		}

		return _isCombatEnded.GetValue(o) is true;
	}

	public static bool TryReadArenaFactions(WorldObject arena, out Faction? attacker, out Faction? defender)
	{
		EnsureResolved();
		attacker = null;
		defender = null;
		if (_arenaType == null || !_arenaType.IsInstanceOfType(arena))
		{
			return false;
		}

		attacker = _attackerFaction?.GetValue(arena) as Faction;
		defender = _defenderFaction?.GetValue(arena) as Faction;
		return true;
	}

	private static void EnsureResolved()
	{
		if (_resolved)
		{
			return;
		}

		_resolved = true;
		_arenaType = AccessTools.TypeByName(ArenaTypeName);
		if (_arenaType == null)
		{
			return;
		}

		_isCombatEnded = AccessTools.Field(_arenaType, "isCombatEnded");
		_attackerFaction = AccessTools.Field(_arenaType, "attackerFaction");
		_defenderFaction = AccessTools.Field(_arenaType, "defenderFaction");
	}
}
