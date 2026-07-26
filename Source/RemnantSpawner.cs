using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace DiplomacyBattleRemnants;

public static class RemnantSpawner
{
	public static bool TrySpawnFromFinishedArena(WorldObject arena, bool sendLetter = true)
	{
		if (arena == null || !arena.Tile.Valid)
		{
			return false;
		}

		if (Find.WorldObjects.AllWorldObjects.Any(o => o is BattlefieldRemnant && o.Tile == arena.Tile))
		{
			return false;
		}

		if (Find.WorldObjects.MapParents.Any(mp => mp.Tile == arena.Tile))
		{
			return false;
		}

		DdRuntime.TryReadArenaFactions(arena, out var attacker, out var defender);

		var remnant = (BattlefieldRemnant)WorldObjectMaker.MakeWorldObject(DBR_DefOf.DBR_BattlefieldRemnant);
		remnant.Tile = arena.Tile;
		remnant.SetFaction(null);
		remnant.attackerName = attacker?.Name ?? "???";
		remnant.defenderName = defender?.Name ?? "???";
		Find.WorldObjects.Add(remnant);

		if (sendLetter)
		{
			Find.LetterStack.ReceiveLetter(
				"DBR_LetterLabel".Translate(),
				"DBR_LetterText".Translate(remnant.attackerName, remnant.defenderName),
				LetterDefOf.NeutralEvent,
				remnant);
		}

		return true;
	}

	public static BattlefieldRemnant? SpawnAtTile(PlanetTile tile, string? attackerName = null, string? defenderName = null)
	{
		if (!tile.Valid)
		{
			return null;
		}

		if (Find.WorldObjects.AllWorldObjects.Any(o => o is BattlefieldRemnant && o.Tile == tile))
		{
			return null;
		}

		if (Find.WorldObjects.MapParents.Any(mp => mp.Tile == tile))
		{
			return null;
		}

		var remnant = (BattlefieldRemnant)WorldObjectMaker.MakeWorldObject(DBR_DefOf.DBR_BattlefieldRemnant);
		remnant.Tile = tile;
		remnant.SetFaction(null);
		remnant.attackerName = attackerName;
		remnant.defenderName = defenderName;
		Find.WorldObjects.Add(remnant);
		return remnant;
	}

	/// <summary>
	/// Убирает remnant с тайла перед новым MapParent (битва/поселение/сайт),
	/// чтобы ванильная/DD генерация шла как обычно.
	/// </summary>
	public static int ClearRemnantsOnTile(PlanetTile tile)
	{
		if (!tile.Valid)
		{
			return 0;
		}

		var toRemove = Find.WorldObjects.AllWorldObjects
			.OfType<BattlefieldRemnant>()
			.Where(r => r.Tile == tile)
			.ToList();

		foreach (var remnant in toRemove)
		{
			if (remnant.HasMap)
			{
				Current.Game.DeinitAndRemoveMap(remnant.Map, notifyPlayer: false);
			}

			Find.WorldObjects.Remove(remnant);
		}

		return toRemove.Count;
	}
}
