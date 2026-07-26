using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace DiplomacyBattleRemnants;

/// <summary>
/// Лёгкая атмосфера боя: кровь, шлак, обломки — без Real Ruins.
/// </summary>
public class GenStep_BattleRemnantDebris : GenStep
{
	public override int SeedPart => 874420331;

	public override void Generate(Map map, GenStepParams parms)
	{
		var cells = map.AllCells.Where(c => c.Standable(map) && !c.Fogged(map) && c.GetEdifice(map) == null).ToList();
		if (cells.Count == 0)
		{
			return;
		}

		ScatterFilth(map, cells, ThingDefOf.Filth_Blood, Rand.Range(18, 36));
		ScatterFilth(map, cells, ThingDefOf.Filth_Dirt, Rand.Range(10, 22));

		var machineBits = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_MachineBits");
		if (machineBits != null)
		{
			ScatterFilth(map, cells, machineBits, Rand.Range(6, 14));
		}

		ScatterThings(map, cells, ThingDefOf.ChunkSlagSteel, Rand.Range(4, 10));
		ScatterThings(map, cells, ThingDefOf.Steel, Rand.Range(0, 3), minStack: 1, maxStack: 8);

		var rag = DefDatabase<ThingDef>.GetNamedSilentFail("Apparel_Pants");
		if (rag != null)
		{
			ScatterThings(map, cells, rag, Rand.Range(0, 2));
		}

		TryScatterBoneTraces(map, cells);
	}

	private static void ScatterFilth(Map map, List<IntVec3> cells, ThingDef filthDef, int count)
	{
		for (var i = 0; i < count; i++)
		{
			var cell = cells.RandomElement();
			FilthMaker.TryMakeFilth(cell, map, filthDef, Rand.RangeInclusive(1, 2));
		}
	}

	private static void ScatterThings(Map map, List<IntVec3> cells, ThingDef? def, int count, int minStack = 1, int maxStack = 1)
	{
		if (def == null || count <= 0)
		{
			return;
		}

		for (var i = 0; i < count; i++)
		{
			var cell = cells.RandomElement();
			if (cell.GetFirstItem(map) != null)
			{
				continue;
			}

			var thing = ThingMaker.MakeThing(def);
			if (thing.def.IsWeapon || thing.def.IsApparel)
			{
				thing.HitPoints = Rand.RangeInclusive(1, GenMath.RoundRandom(thing.MaxHitPoints * 0.35f));
			}
			else if (thing.def.stackLimit > 1)
			{
				thing.stackCount = Rand.RangeInclusive(minStack, maxStack);
			}

			GenPlace.TryPlaceThing(thing, cell, map, ThingPlaceMode.Near);
		}
	}

	private static void TryScatterBoneTraces(Map map, List<IntVec3> cells)
	{
		var boneDefs = new List<ThingDef>();
		foreach (var name in new[] { "Skull", "Bone" })
		{
			var d = DefDatabase<ThingDef>.GetNamedSilentFail(name);
			if (d != null)
			{
				boneDefs.Add(d);
			}
		}

		if (boneDefs.Count == 0)
		{
			return;
		}

		var n = Rand.Range(1, 4);
		for (var i = 0; i < n; i++)
		{
			ScatterThings(map, cells, boneDefs.RandomElement(), 1);
		}
	}
}
