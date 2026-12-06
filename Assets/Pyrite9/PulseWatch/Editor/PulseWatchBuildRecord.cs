// Pyrite9 Pulse Watch — last build per avatar (inspector section 'Last build'). Since 0.1.6 the store is the Kit's
//   KitBuildRecord<PwBuildEntry> (Editor/Kit/Core/KitBuildRecord.cs): the same file Library/Pyrite9PulseWatch/last_builds.json
//   keyed by avatar name, so records from 0.1.3–0.1.5 still read. Library is per project and outside git, so nothing is left in
//   the user's assets. A failed read counts as 'no record'. avatar · time · version · built · warnings are the Kit's
//   KitBuildEntry; the facts below are Pulse Watch's.
#if UNITY_EDITOR
using Pyrite9.PulseWatch.Kit;

namespace Pyrite9.PulseWatch
{
    [System.Serializable]
    public class PwBuildEntry : KitBuildEntry
    {
        public int side;             // PulseWatchSide (the default wrist)
        public float scale;          // the forearm's scale s (that wrist's forearm vs. the reference)
        public float size = 1f;      // D76: the inspector's size k — the watch is scale x size (records from 0.1.4 and before: 1)
        public float overSleeve = 1f; // D77: the inspector's show over sleeve m — the depth bias is DepthBias x scale x m (older records: 1)
        public int utcOffsetMinutes;
        public bool autoTimeZone;
        public bool daylightSaving;  // a daylight saving rule was baked (D72 — the watch switches by date)
        public bool hour12;          // the 12-hour clock with AM / PM was baked (D74)
        public int syncedBits;
        public int fxLayers;
        public int contacts;         // receivers + senders
        public int featuresOn;       // of the 13 feature switches (the name tag and the scan's depth light count, the debug meter does not)
        public bool debugMeter;
        public string installTo = "";   // D75: where the submenu was put ("" = the root), as in the build log
        public string menuPath = "";    // where it is in the built Expression Menu (after MA), "" = not found
        public bool menuChecked;        // the check after MA ran (false in records from 0.1.3 and before — no 'Menu' line then)
    }
}
#endif
