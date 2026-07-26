using LudeonTK;
using RimWorld;
using Verse;

namespace DiplomacyBattleRemnants;

public static class DBR_DebugActions
{
	[DebugAction("Diplomacy Battle Remnants", "Spawn remnant on selected tile",
		actionType = DebugActionType.ToolWorld,
		allowedGameStates = AllowedGameStates.PlayingOnWorld)]
	private static void SpawnRemnantOnTile()
	{
		var tile = Find.WorldSelector.SelectedTile;
		if (!tile.Valid)
		{
			Messages.Message("Select a world tile first.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		var remnant = RemnantSpawner.SpawnAtTile(tile, "DebugA", "DebugB");
		if (remnant == null)
		{
			Messages.Message("Cannot spawn remnant (tile occupied or already has one).", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		Messages.Message("Battlefield remnant spawned.", MessageTypeDefOf.TaskCompletion, historical: false);
	}
}
