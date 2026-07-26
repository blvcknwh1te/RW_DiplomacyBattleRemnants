using System.Text;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace DiplomacyBattleRemnants;

public class BattlefieldRemnant : MapParent
{
	public string? attackerName;
	public string? defenderName;

	public override string GetInspectString()
	{
		var sb = new StringBuilder(base.GetInspectString());
		if (!attackerName.NullOrEmpty() && !defenderName.NullOrEmpty())
		{
			if (sb.Length > 0)
			{
				sb.AppendLine();
			}

			sb.Append("DBR_InspectFactions".Translate(attackerName, defenderName));
		}

		return sb.ToString();
	}

	public override bool ShouldRemoveMapNow(out bool alsoRemoveWorldObject)
	{
		alsoRemoveWorldObject = false;
		if (Map.mapPawns.AnyPawnBlockingMapRemoval)
		{
			return false;
		}

		if (TransporterUtility.IncomingTransporterPreventingMapRemoval(Map))
		{
			return false;
		}

		return true;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref attackerName, "DBR_attackerName");
		Scribe_Values.Look(ref defenderName, "DBR_defenderName");
	}
}
