using HarmonyLib;
using Verse;

namespace DiplomacyBattleRemnants;

public class DiplomacyBattleRemnantsMod : Mod
{
	public const string HarmonyId = "local.DiplomacyBattleRemnants";
	public const string DdPackageId = "nilchei.dynamicdiplomacycontinued";

	public DiplomacyBattleRemnantsMod(ModContentPack content) : base(content)
	{
	}
}

[StaticConstructorOnStartup]
public static class DiplomacyBattleRemnantsBootstrap
{
	static DiplomacyBattleRemnantsBootstrap()
	{
		var harmony = new Harmony(DiplomacyBattleRemnantsMod.HarmonyId);

		if (!DdRuntime.IsActive)
		{
			Log.Warning("[DiplomacyBattleRemnants] " + "DBR_DdMissing".Translate());
			return;
		}

		if (!DdRuntime.TryResolveArenaType(out var _))
		{
			Log.Warning("[DiplomacyBattleRemnants] DD loaded, but MapParentNPCArena type not found — remnant hooks skipped.");
			return;
		}

		harmony.PatchAll();
		Log.Message("[DiplomacyBattleRemnants] hooked DD arena cleanup → battlefield remnants.");
	}
}
