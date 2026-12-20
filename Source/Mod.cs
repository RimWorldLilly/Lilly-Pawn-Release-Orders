using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace Lilly.PawnReleaseOrders
{
    public sealed class PawnReleaseOrdersMod : Mod
    {
        internal static PawnReleaseOrdersSettings Settings { get; private set; }

        public PawnReleaseOrdersMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<PawnReleaseOrdersSettings>();
            new Harmony("lilly.pawnreleaseorders").PatchAll(Assembly.GetExecutingAssembly());
        }

        public override string SettingsCategory()
        {
            return "Lilly_PRO_SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("Lilly_PRO_SettingsDescription".Translate());
            listing.Gap(8f);
            listing.CheckboxLabeled(
                "Lilly_PRO_AutoRescue".Translate(),
                ref Settings.AutoRescueDownedNonHostiles,
                "Lilly_PRO_AutoRescueTooltip".Translate());
            listing.Gap(4f);
            listing.CheckboxLabeled(
                "Lilly_PRO_AutoArrest".Translate(),
                ref Settings.AutoArrestHostiles,
                "Lilly_PRO_AutoArrestTooltip".Translate());
            listing.End();
        }
    }

    public sealed class PawnReleaseOrdersSettings : ModSettings
    {
        public bool AutoRescueDownedNonHostiles = true;
        public bool AutoArrestHostiles = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref AutoRescueDownedNonHostiles, "autoRescueDownedNonHostiles", true);
            Scribe_Values.Look(ref AutoArrestHostiles, "autoArrestHostiles", true);
            base.ExposeData();
        }
    }
}
