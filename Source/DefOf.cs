using RimWorld;
using Verse;

namespace DiplomacyBattleRemnants;

[DefOf]
public static class DBR_DefOf
{
	public static WorldObjectDef DBR_BattlefieldRemnant = null!;

	static DBR_DefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(DBR_DefOf));
	}
}
