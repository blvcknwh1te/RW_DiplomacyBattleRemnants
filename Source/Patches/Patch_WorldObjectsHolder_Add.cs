using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace DiplomacyBattleRemnants.Patches;

/// <summary>
/// Перед появлением нового MapParent на тайле с remnant — снимаем remnant,
/// чтобы новая битва/сайт/поселение генерировались без нашего оверлея.
/// </summary>
[HarmonyPatch(typeof(WorldObjectsHolder), nameof(WorldObjectsHolder.Add))]
public static class Patch_WorldObjectsHolder_Add
{
	public static void Prefix(WorldObject o)
	{
		if (o is not MapParent mp)
		{
			return;
		}

		if (mp is BattlefieldRemnant)
		{
			return;
		}

		if (!mp.Tile.Valid)
		{
			return;
		}

		RemnantSpawner.ClearRemnantsOnTile(mp.Tile);
	}
}
