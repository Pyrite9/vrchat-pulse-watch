// Pyrite9 Pulse Watch — inspector section MENU (D75): where the 'Pulse Watch' submenu goes. Since 0.1.6 the Kit's MenuInstall
//   (Editor/Kit/MenuInstall/ — the fields, the avatar's menu tree, the warning; stamped from the Kit project) draws it: one
//   'Install to' row (a menu asset, or the MA Menu Item picked in the tree — oneRow) and the tree. The fields are the same
//   (installTo, installToItem), so settings from 0.1.4 / 0.1.5 carry over. This file keeps its name and GUID so importing over an
//   older version replaces the old tree code here instead of leaving it behind (a unitypackage import never removes files).
#if UNITY_EDITOR
using UnityEngine.UIElements;

namespace Pyrite9.PulseWatch
{
    public partial class PulseWatchEditor
    {
        static readonly string[] MenuWhat = { "the 'Pulse Watch' submenu", "「Pulse Watch」サブメニュー", "'Pulse Watch' 하위 메뉴" };

        // ---------------------------------------------------------------- 02 menu
        VisualElement MenuSection() => MenuInstallSection("installTo", "installToItem", MenuWhat, oneRow: true);
    }
}
#endif
