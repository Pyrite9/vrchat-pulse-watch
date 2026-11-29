using UnityEngine;
using VRC.SDKBase;

namespace Pyrite9.PulseWatch
{
    public enum PulseWatchSide { Left = 0, Right = 1 }
    public enum PulseWatchMenuLanguage { English = 0, Japanese = 1, Korean = 2 }

    /// <summary>
    /// Wrist watch settings. Editor-only (stripped from the uploaded avatar); the build plugin (Editor/PulseWatchPlugin.cs)
    /// places the watch on the avatar's wrist and builds the look-at-wrist detection, the pop-up panel, menu and FX layers.
    /// A radar disc lying on the wrist with the wearer's clock plate below it, turned upright to the wearer's view and shown only
    /// while the wrist is turned to the eyes (docs/pulse-watch.md, layout D16-D18); the features below switch on and off (D32).
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Pyrite9/Pulse Watch")]
    public class PulseWatch : MonoBehaviour, IEditorOnly
    {
        [Tooltip("Expression Menu labels (and the inspector's text), applied at build.")]
        public PulseWatchMenuLanguage menuLanguage = PulseWatchMenuLanguage.English;

        [Tooltip("Wrist the watch is worn on at first. The menu (Pulse Watch > Settings > Wear on right wrist) switches it in game; Settings > Wear on inside of wrist moves it to the palm side.")]
        public PulseWatchSide side = PulseWatchSide.Left;

        // D75: where the built 'Pulse Watch' submenu goes. Both empty = the Expression Menu root (as before 0.1.4)
        [Tooltip("The menu the 'Pulse Watch' submenu goes in — empty: the Expression Menu root. It must be a menu in this avatar's Expression Menu (or one a Modular Avatar installer adds), or the submenu is left out.")]
        public VRC.SDK3.Avatars.ScriptableObjects.VRCExpressionsMenu installTo;
        // an MA Menu Item (the inspector only takes one). Typed Component so this runtime assembly needs no Modular Avatar reference —
        // a new reference here made the first compile after importing over 0.1.3 fail once (CS0246) before Unity re-read the asmdef
        [Tooltip("Or an MA Menu Item submenu of this avatar (Submenu Source: Children) — the 'Pulse Watch' submenu goes in it. Used before Install to when both are set.")]
        public Component installToItem;

        // D68: baked at build (no parameters). Defaults = PulseWatchConst.Accent / WaypointColor
        [Header("Colors")]
        [Tooltip("The hologram's accent (hands, gauges, highlights) and the scan wave. Applied at build.")]
        public Color accentColor = new Color(1f, 0.88f, 0.05f);
        [Tooltip("The waypoint's laser, mark, name tag and reticle, its arrow on the disc and the waypoint button. Applied at build.")]
        public Color waypointColor = new Color(0.30f, 0.85f, 1f);

        [Header("Placement")]
        // D76 (0.1.5): ranges widened from [0.6, 1] / [0.03, 0.2] — the build's Sanitize pulls values back to these
        [Range(0.3f, 1f), Tooltip("Where along the forearm (elbow 0 -> wrist joint 1) the watch sits.")]
        public float alongForearm = 0.88f;
        [Range(0.02f, 0.4f), Tooltip("Height of the watch face above the forearm's axis, as a share of the forearm length.")]
        public float wristRadius = 0.09f;
        // D76 (0.1.5): k on the forearm's scale s — the watch itself (disc, plate, tabs, glass, drip) is s x k; where it sits and
        // the detection stay on s. Baked at build, so others see the same size. Older components read the default 1
        [Range(0.5f, 2f), Tooltip("Size of the watch: multiplies the size fitted to the forearm (1 = as fitted). Applied at build — others see the same size.")]
        public float size = 1f;
        // D77 (0.1.5): m on the watch's depth bias (DepthBias x s) — draws the watch over sleeves / hands this many times farther
        // in front of it. Baked at build. Older components read the default 1
        [Range(1f, 4f), Tooltip("Show over sleeve: the watch draws over clothes and hands within this many times its usual distance in front of it (1 = as before). Raise the face height first.")]
        public float overSleeve = 1f;

        [Header("Detection (degrees)")]
        [Tooltip("Watch face toward the eyes: opens inside this angle (normal sensitivity). Loose / strict add +-10.")]
        [Range(10f, 60f)] public float faceOpen = 40f;
        [Tooltip("...and closes outside this angle (normal sensitivity).")]
        [Range(20f, 80f)] public float faceClose = 55f;
        [Tooltip("Watch near the middle of the view (head forward vs. direction to the watch): opens inside this angle.")]
        [Range(10f, 70f)] public float gazeOpen = 45f;
        [Range(20f, 85f)] public float gazeClose = 60f;
        [Tooltip("Both conditions have to hold this long before the panel opens (s).")]
        [Range(0f, 1f)] public float dwell = 0.15f;

        [Header("Time")]
        [Tooltip("Use this PC's time zone (its standard offset) when the avatar is built. Off = the offset below.")]
        public bool autoTimeZone = true;
        [Tooltip("Wearer's standard UTC offset in minutes (Korea / Japan +540, UK 0, US Eastern -300, India +330). Everyone sees this time.")]
        [Range(-720, 840)] public int utcOffsetMinutes = 540;
        [Tooltip("Show the clock as 12-hour time with AM / PM (03:24 PM) instead of 24-hour (15:24). Everyone sees the same 12-hour time. Applied at build.")]
        public bool hour12 = false;

        // Features (docs/pulse-watch.md 5-1, D32): a feature switched off is left out of the build entirely — no layers,
        // parameters, contacts or menu items
        [Header("Radar")]
        [Tooltip("Players' heads around you on a 12-direction x 5-ring grid out to 14 m, shown on the disc under the clock, with the occupied-cell count — to you only (others see the empty rings). 120 Local Only contacts, no FX layer of its own (in the shared value layer).")]
        public bool radar = true;

        [Header("Scan")]
        [Tooltip("Opening the watch sends a scan wave from your eyes out to 14 m — to you only. With a depth texture it runs over floors, walls and people; without one, a ring of light and a floor grid. Not again within 5 s. 1 FX layer.")]
        public bool scan = true;
        [Tooltip("Makes the depth texture in worlds that have none, so the wave runs over floors and walls everywhere: a directional light with shadows, on for the wave only and on your side only. It lights nothing and casts no visible shadow (strength 0, an empty layer). 1 real Light — Performance Very Poor together with the flashlight's.")]
        public bool scanDepth = true;

        [Header("Waypoint")]
        [Tooltip("A button under the clock: press it with the other hand's index, that hand pointing, for a laser; pull that hand's trigger to mark where it hits — floor, wall or ceiling (menu on desktop); the disc shows its direction and distance. 4 synced bits, 2 VRC Raycasts, 5 FX layers.")]
        public bool waypoint = true;
        [Tooltip("A name tag above the mark: your name in a small dark tab, bobbing with it and keeping its size in the world like the mark (others see it when the mark is shown to them). Baked when the avatar is built. 1 quad, 1 small texture.")]
        public bool waypointName = true;
        [Tooltip("The name on the tag. Empty = the display name of the account signed in to the VRChat SDK when the avatar is built (rebuild after a name change).")]
        public string waypointNameText = "";

        [Header("Flashlight")]
        [Tooltip("A second tab beside the waypoint button: press it with the other index, that hand pointing (or the menu), to light a spot lamp from the watch toward where you look, with a short beam from the watch. You see it, others don't. 1 real Light (Performance: Poor), 2 FX layers.")]
        public bool flashlight = true;

        [Header("Display")]
        [Tooltip("The disc's outer ring glows while you speak (built-in Voice) and turns red with a mic mark while you are muted (MuteSelf). 2 FX layers.")]
        public bool voiceRing = true;
        [Tooltip("Your frame rate above the seconds on the clock — on your own screen only, no FX layer of its own (in the shared value layer).")]
        public bool fps = true;
        [Tooltip("The watch's world position (X Y Z, 0.1 m) next to the date on the clock. Shader only.")]
        public bool coordinates = true;
        [Tooltip("North on the disc's ring — a triangle and an N that turn as you turn (the world's +Z is north). One skinned quad over the disc, no FX layer.")]
        public bool compass = true;
        [Tooltip("How long you have been in this world (from the avatar's load) right of the seconds gauge — on your own screen only. 1 FX layer.")]
        public bool sessionTime = true;
        [Tooltip("Frosted glass: a smoky glass behind the disc and the clock that catches the surroundings softly (the world's reflection probe, blurred) with a faint sheen. No screen copy (no GrabPass), 2 quads.")]
        public bool frost = true;
        [Tooltip("Seen from the side, the hologram's light runs straight down to your wrist; gone when you look at the watch, so the radar stays sharp. No screen copy: it reads a picture of this watch baked at build time (2 small textures, about 0.5 MB) and draws the time, radar, mute and voice live. 1 more material on the disc, 1 quad.")]
        public bool drip = true;

        [Header("Prototype")]
        [Tooltip("Debug meter above the forearm (owner only, menu toggle, starts shown): face / gaze closeness with the open (bright) and close (dim) marks. Off = not built. 1 FX layer.")]
        public bool debugMeter = false;
    }
}
