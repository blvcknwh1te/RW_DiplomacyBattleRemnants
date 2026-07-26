using System.Linq;
using DiplomacyBattleRemnants.Patches;
using RimWorld.Planet;
using Verse;

namespace DiplomacyBattleRemnants;

public class WorldComponent_PendingRemnants : WorldComponent
{
	private const int MaxAgeTicks = 180000;
	private const int CheckInterval = 60;

	public WorldComponent_PendingRemnants(World world) : base(world)
	{
	}

	public override void WorldComponentTick()
	{
		if (Patch_MapParentNPCArena_BattleEnd.Pending.Count == 0)
		{
			return;
		}

		if (Find.TickManager.TicksGame % CheckInterval != 0)
		{
			return;
		}

		var n = Patch_MapParentNPCArena_BattleEnd.Pending.Count;
		for (var i = 0; i < n; i++)
		{
			var p = Patch_MapParentNPCArena_BattleEnd.Pending.Dequeue();
			if (Find.TickManager.TicksGame - p.TickQueued > MaxAgeTicks)
			{
				continue;
			}

			if (Find.WorldObjects.AllWorldObjects.Any(o => o is BattlefieldRemnant && o.Tile == p.Tile))
			{
				continue;
			}

			if (Find.WorldObjects.MapParents.Any(mp => mp.Tile == p.Tile))
			{
				Patch_MapParentNPCArena_BattleEnd.Pending.Enqueue(p);
				continue;
			}

			RemnantSpawner.SpawnAtTile(p.Tile, p.Attacker, p.Defender);
		}
	}
}
