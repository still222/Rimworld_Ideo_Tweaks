using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace StkIdeoNerf;

[StaticConstructorOnStartup]
public static class Startup
{
	static Startup()
	{
		var harmony = new Harmony("stk.ideotweaks");

		// Check and send a log warning if anything else patches role limits
		var method = AccessTools.Method(typeof(IdeoFoundation), nameof(IdeoFoundation.CanAdd));
		var patchInfo = Harmony.GetPatchInfo(method);
		if (patchInfo != null)
		{
			List<string> otherOwners = [];
			foreach (var patches in new[] { patchInfo.Prefixes, patchInfo.Postfixes, patchInfo.Transpilers })
				foreach (var patch in patches)
					if (patch.owner != harmony.Id && !otherOwners.Contains(patch.owner))
						otherOwners.Add(patch.owner);

			if (otherOwners.Count > 0)
			{
				Log.Warning("[StkIdeoTweaks] Other mods patch ideo role limits:");
				foreach (string owner in otherOwners)
					Log.Warning($" - {owner}");
			}

		}

		harmony.PatchAll();
	}

}
