"""Supervisor decisions for the command reconciliation (Everything 1.5 commands against the toolbar).

Each entry: key "menu|command" -> decision. Short helpers build the decision dicts.
Classes: present (a toolbar command or gesture does this), delegated (handed to Everything or the shell),
absent (no toolbar counterpart), variant (numbered or positional variant of a command counted elsewhere),
surface (a named part of the Everything window, not a command), backend (Everything-internal command),
see-feature (covered by the registry feature named in the decision).
Sources for toolbar counterparts: ExpandedSearchWindow.xaml (menu), SearchResultsView.xaml (compact result context menu),
SearchBox.xaml (search box context menu), SearchCommands.cs and ExpandedSearchWindow.xaml.cs (gestures),
EditOperationPlanner.cs (edit keys), EverythingToolbar.Launcher/TrayIcon.cs (tray menu).
"""

EXP, COMP, BOTH, TRAY = "expanded", "compact", "both", "tray"


def P(t, s, f, n=None):
    return {"toolbar": t, "surface": s, "feature": f, "class": "present", "note": n}


def D(t, s, f, n=None):
    return {"toolbar": t, "surface": s, "feature": f, "class": "delegated", "note": n}


def A(f, n=None):
    return {"feature": f, "class": "absent", "note": n}


def V(f, n=None):
    return {"feature": f, "class": "variant", "note": n}


def S(f, n=None):
    return {"feature": f, "class": "surface", "note": n}


def B(f, n=None):
    return {"feature": f, "class": "backend", "note": n}


def F(f, n=None):
    return {"feature": f, "class": "see-feature", "note": n}


MENU_ITEM = lambda path: "%s (ExpandedSearchWindow.xaml)" % path
CTX = lambda name: "%s (SearchResultsView.xaml)" % name
KEYS = lambda text: "%s (keyboard gesture)" % text

OVERRIDES = {
    # ---- file
    "file|exit": P("Quit (EverythingToolbar.Launcher/TrayIcon.cs:36-37)", TRAY, "UI-046", "No File > Exit item in the expanded window menu; quitting is on the tray icon menu."),
    "file|open filelist": D(MENU_ITEM("Tools > Open File List in Everything…"), EXP, "ACTION-019", "File list is opened in Everything itself."),
    "file|close filelist": A("ACTION-019"),
    "file|next tab": P(KEYS("Ctrl+Tab"), EXP, "UI-003", "Gesture only; no menu item."),
    "file|prev tab": P(KEYS("Ctrl+Shift+Tab"), EXP, "UI-003", "Gesture only; no menu item."),
    "file|next window": A("UI-002"), "file|prev window": A("UI-002"),
    "file|tab": V("UI-003", "Root of the numbered tab commands."),
    "file|open custom open command start": V("ACTION-015"),
    "file|copy column value start": V("RESULTS-030"),
    "file|open": P("Enter; %s" % CTX("Open"), BOTH, "ACTION-001"),
    "file|open new": A("ACTION-001", "Exact meaning of this command in Everything 1.5 is not documented; to confirm live."),
    "file|open with": P("%s; %s (compact). Expanded window: Windows shell context menu" % (CTX("Open with..."), CTX("Open with... > Choose app")), COMP, "ACTION-003"),
    "file|edit": A("UI-016", "Everything opens the file in a text editor; the toolbar has no Edit command for files (the Edit menu holds clipboard commands)."),
    "file|play": A("ACTION-027"), "file|print": A("ACTION-027"), "file|print to": A("ACTION-027"),
    "file|preview": P("Space toggles the preview of the selected item (SearchResultsView.xaml.cs:269-276); %s" % MENU_ITEM("View > Toggle Preview [Ctrl+P]"), BOTH, "UI-037"),
    "file|open with default verb": V("ACTION-001"),
    "file|open and close": P(KEYS("The window always closes after opening an item (SearchCommands.cs:187-195)"), BOTH, "RESULTS-022", "Always on; not a separate command."),
    "file|explore path": P("Ctrl+Enter; %s" % CTX("Open Path"), BOTH, "ACTION-002"),
    "file|permanently delete": A("ACTION-008", "Shift+Delete is not mapped."),
    "file|rename": P(KEYS("F2 (EverythingToolbar.Platform/Shell/EditOperationPlanner.cs:107-129)"), EXP, "ACTION-010"),
    "file|read extended information": A("RESULTS-020"),
    "file|create shortcut": A("ACTION-026", "Available only through the Windows shell context menu in the expanded window."),
    "file|set run count": A("ACTION-018"),
    "file|open and do not close": A("RESULTS-022"),
    "file|open most run": A("ACTION-028"), "file|open last run": A("ACTION-028"),
    "file|open top result": A("RESULTS-018"), "file|open bottom result": A("RESULTS-018"),
    "file|omit": F("SEARCH-053"), "file|omit extension": F("SEARCH-053"), "file|unomit": F("SEARCH-053"),
    "file|temporarily omit": F("SEARCH-054"), "file|temporarily omit extension": F("SEARCH-054"),
    "file|copy mouseover column value": A("RESULTS-030"), "file|search mouseover column value": A("SEARCH-063"),
    "file|copy path with quotes": F("ACTION-006"), "file|copy full path and name with quotes": F("ACTION-006"),
    "file|search in everything": P("%s (compact); %s (expanded)" % (CTX("Show in Everything"), MENU_ITEM("Tools > Everything")), BOTH, "ACTION-028", "Opens Everything with the toolbar's search."),
    "file|search path in everything": A("ACTION-028"),
    "file|copy full path and name with forward slashes": A("ACTION-006"),
    "file|increment run count": F("ACTION-018", "Run count is incremented by Everything when an item is opened."),
    "file|decrement run count": A("ACTION-018"), "file|clear run count": A("ACTION-018"),
    "file|explore in everything": F("ACTION-028"), "file|explore path in everything": F("ACTION-028"),
    "file|set file list slot": F("SEARCH-058"),
    "file|reindex properties": B("PROPERTY-017"),
    "file|move to recycle bin": P("%s; Delete key" % MENU_ITEM("Edit > Delete [Del]"), EXP, "ACTION-008"),
    "file|clear recent file lists": A("ACTION-019"),
    "file|remove selection from index no prompt": B("SETTINGS-042"), "file|remove selection from index": B("SETTINGS-042"),
    "file|explore": F("ACTION-002", "A folder opens in Explorer through Open."),
    "file|copy csv": A("RESULTS-028"), "file|copy tsv no header": A("RESULTS-028"), "file|copy tsv with header": A("RESULTS-028"),
    "file|copy csv no header": A("RESULTS-028"), "file|copy csv with header": A("RESULTS-028"),
    "file|custom verb": F("ACTION-015"), "file|custom open command": F("UI-048"),
    "file|filelist history first": V("ACTION-019"), "file|filelist history allow mod first": V("ACTION-019"),
    # ---- edit
    "edit|cut": P(MENU_ITEM("Edit > Cut [Ctrl+X]") + "; Ctrl+X on the result list", EXP, "ACTION-007"),
    "edit|copy": P(MENU_ITEM("Edit > Copy [Ctrl+C]") + "; Ctrl+C on the result list", EXP, "ACTION-007"),
    "edit|paste": P(MENU_ITEM("Edit > Paste [Ctrl+V]") + "; Ctrl+V on the result list", EXP, "ACTION-007"),
    "edit|select all": A("RESULTS-016"), "edit|invert selection": A("RESULTS-016"), "edit|deselect all": A("RESULTS-016"),
    "edit|copy to": A("ACTION-009"), "edit|move to": A("ACTION-009"),
    "edit|advanced copy to": A("ACTION-009"), "edit|advanced move to": A("ACTION-009"),
    "edit|go to": A("RESULTS-026"), "edit|advanced set file time": A("ACTION-013"),
    "edit|undo": A("ACTION-012"), "edit|redo": A("ACTION-012"), "edit|undo history": A("ACTION-012"),
    "edit|find prev": A("SEARCH-048"), "edit|find next": A("SEARCH-048"),
    "edit|appcommand copy": V("ACTION-007"), "edit|appcommand cut": V("ACTION-007"), "edit|appcommand paste": V("ACTION-007"), "edit|appcommand delete": V("ACTION-008"),
    "edit|quick find": A("SEARCH-048"), "edit|toggle findbar": A("SEARCH-048"), "edit|close findbar": A("SEARCH-048"),
    "edit|find and select": A("RESULTS-017"),
    # ---- view
    "view|zoom in": A("UI-007"), "view|zoom out": A("UI-007"), "view|zoom reset": A("UI-007"),
    "view|toggle fullscreen": A("UI-009"), "view|auto fit": A("UI-006"), "view|auto size": A("RESULTS-004"),
    "view|refresh": A("RESULTS-025"),
    "view|sort by ascending": P(MENU_ITEM("View > Sort By > Ascending"), EXP, "RESULTS-005"),
    "view|sort by descending": P(MENU_ITEM("View > Sort By > Descending"), EXP, "RESULTS-005"),
    "view|ontop never": A("UI-010"), "view|ontop always": A("UI-010"), "view|ontop while searching": A("UI-010"),
    "view|toggle ltr rtl": A("UI-001"),
    "view|increase thumbnail size": A("RESULTS-002"), "view|decrease thumbnail size": A("RESULTS-002"),
    "view|toggle filters": P("Filters tab of the navigation sidebar (ExpandedSearchWindow.xaml:429-482)", EXP, "UI-035"),
    "view|medium icons": A("RESULTS-036"), "view|extra large icons": A("RESULTS-036"),
    "view|sort by randomize": A("RESULTS-008"), "view|sort by advanced sort": A("RESULTS-007"), "view|sort by other": A("RESULTS-006"),
    "view|theme default": F("UI-038"), "view|theme standard": F("UI-038"), "view|theme dark": F("UI-038"),
    "view|sort by mix toggle": A("RESULTS-008"),
    "view|window frame caption and border": A("UI-011"), "view|window frame thick border": A("UI-011"),
    "view|window frame thin border": A("UI-011"), "view|window frame no border": A("UI-011"), "view|window frame get mode": B("UI-011"),
    "view|filter toolbar on right": F("UI-033"), "view|filter toolbar on left": F("UI-033"),
    "view|toggle folders sidebar": P("Ctrl+B toggles the navigation sidebar; Folders tab (ExpandedSearchWindow.xaml:429-482)", EXP, "UI-034"),
    "view|toggle filters sidebar": P("Ctrl+B; Filters tab (ExpandedSearchWindow.xaml:429-482)", EXP, "UI-035"),
    "view|toggle property request visible column only": B("SETTINGS-025"),
    "view|find <property> duplicates": F("SEARCH-052"), "view|find <property> distinct": F("PROPERTY-015"),
    "view|find <property> unique": F("PROPERTY-015"), "view|clear find duplicates": F("SEARCH-052"),
    "view|close pane": A("UI-035"),
    "view|header toggle": A("RESULTS-035"), "view|header show": A("RESULTS-035"), "view|header hide": A("RESULTS-035"),
    "view|toggle bookmarks sidebar": P("Bookmarks tab of the navigation sidebar (ExpandedSearchWindow.xaml:429-482)", EXP, "UI-036"),
    "view|sort by toggle ascending": P(MENU_ITEM("View > Sort By > Ascending / Descending"), EXP, "RESULTS-005"),
    "view|toggle filter bar": F("UI-033"),
    # ---- search
    "search|close button": A("UI-043"),
    "search|toggle regex": P("Regular Expressions (SearchBox.xaml); %s" % MENU_ITEM("Search > Regex [Ctrl+Shift+R]"), BOTH, "SEARCH-008"),
    "search|filter add": F("SEARCH-056"), "search|filter organize": F("SEARCH-056"), "search|filter edit": F("SEARCH-056"),
    "search|filter copy": F("SEARCH-056"), "search|filter delete": F("SEARCH-056"),
    "search|insert function": A("SEARCH-047"),
    "search|search as you type toggle": F("SEARCH-044"),
    "search|filter select": P(KEYS("Ctrl+D0 to Ctrl+D9; FilterSelector"), BOTH, "SEARCH-056"),
    "search|filter next": P(KEYS("Tab (SearchCommands.cs:97)"), BOTH, "BOOKMARK-008"),
    "search|filter prev": P(KEYS("Shift+Tab (SearchCommands.cs:97)"), BOTH, "BOOKMARK-008"),
    # ---- tools
    "tools|statistics": B("SETTINGS-060"), "tools|connect to etp server": B("SETTINGS-054"), "tools|disconnect from etp server": B("SETTINGS-054"),
    "tools|options": P("Preferences (SettingsControl.xaml context menu); tray icon menu; toolbar menu", BOTH, "SETTINGS-001", "Opens the toolbar's own settings window."),
    "tools|console": A("UI-049"), "tools|editor": A("UI-049"), "tools|compare file lists": A("ACTION-021"),
    "tools|import and export settings": F("SETTINGS-023"),
    "tools|debug verbose": A("UI-049"), "tools|start debug logging": A("UI-049"), "tools|stop debug logging": A("UI-049"), "tools|debug config": A("UI-049"),
    "tools|toggle service debug verbose": B("UI-049"), "tools|start service debug logging": B("UI-049"), "tools|stop service debug logging": B("UI-049"),
    "tools|reload bookmarks": B("UI-023"), "tools|reload config": B("UI-023"), "tools|reload filters": B("UI-023"),
    "tools|reload macros": B("UI-023"), "tools|reload omit results": B("UI-023"), "tools|reload property user values": B("UI-023"),
    "tools|organize run history": F("BOOKMARK-016"),
    # ---- window and help
    "window|next frame": A("UI-052"), "window|prev frame": A("UI-052"),
    "help|about everything": P(MENU_ITEM("Help > About"), EXP, "UI-050", "The toolbar's own About box."),
    "help|troubleshooting information": A("UI-025"),
    # ---- history
    "history|recently closed tabs": A("UI-003"), "history|recently closed windows": A("UI-002"),
    "history|recently closed tab": A("UI-003"), "history|recently closed window": A("UI-002"),
    "history|back": F("BOOKMARK-012"), "history|forward": F("BOOKMARK-012"), "history|home": F("SEARCH-057"),
    "history|item start": V("BOOKMARK-010"), "history|item allow mod start": V("BOOKMARK-010"),
    "history|organize search history": F("BOOKMARK-014"),
    "history|select search history": P("%s; Ctrl+Up and Ctrl+Down" % MENU_ITEM("Search > History"), BOTH, "BOOKMARK-011"),
    "history|restore previous session": F("BOOKMARK-018"),
    "history|reopen all tabs": A("UI-003"), "history|reopen all windows": A("UI-002"),
    # ---- index
    "index|update all folders now": B("SETTINGS-037"), "index|force rebuild": B("SETTINGS-043"), "index|journal": B("SETTINGS-044"),
    "index|monitor changes": B("SETTINGS-046"), "index|pause monitors": B("SETTINGS-046"), "index|stop monitors": B("SETTINGS-046"),
    "index|get monitor state": B("SETTINGS-046"), "index|update property indexes": B("PROPERTY-017"),
    "index|pause property index": B("PROPERTY-016"), "index|is property index paused": B("PROPERTY-016"),
    "index|clear temp result omissions": F("SEARCH-054"), "index|toggle result omissions": F("SEARCH-053"),
    "index|is result omissions enabled": B("SEARCH-053"), "index|clear result omissions": F("SEARCH-053"),
    "index|clear result omissions no prompt": F("SEARCH-053"), "index|organize result omissions": F("SEARCH-055"),
    "index|toggle temp result omissions": F("SEARCH-054"), "index|is temp result omissions enabled": B("SEARCH-054"),
    "index|rescan first": V("SETTINGS-035"),
    # ---- search box
    "search box|focus": P(KEYS("Ctrl+F (ExpandedSearchWindow.xaml.cs:214-221); the search box is focused when the window opens"), BOTH, "UI-026"),
    "search box|word delete to start": A("UI-026"), "search box|word delete to end": A("UI-026"),
    "search box|auto complete": F("SEARCH-045"),
    "search box|toggle search history": P("%s; Ctrl+Up and Ctrl+Down" % MENU_ITEM("Search > History"), BOTH, "BOOKMARK-011"),
    "search box|toggle all search history": P(MENU_ITEM("Search > History"), EXP, "BOOKMARK-011"),
    "search box|paste without punctuation": A("UI-026"), "search box|paste or newlines": A("UI-026"), "search box|paste literal space": A("UI-026"),
    "search box|clear": A("UI-043"), "search box|undo": A("UI-026", "No undo command; the text box's built-in Ctrl+Z was not verified."),
    "search box|paste and go": A("UI-026"),
    "search box|select all": P("Select-all on focus (SearchBox.xaml.cs:238-243); Ctrl+A is the text box default", BOTH, "UI-045"),
    "search box|search function content search": P(MENU_ITEM("Search > Advanced Search… [Ctrl+Shift+A]"), EXP, "SEARCH-046"),
    "search box|search function located in": P(MENU_ITEM("Search > Advanced Search… [Ctrl+Shift+A]"), EXP, "SEARCH-046"),
    "search box|search function modified before": P(MENU_ITEM("Search > Advanced Search… [Ctrl+Shift+A]"), EXP, "SEARCH-046"),
    "search box|search function modified after": P(MENU_ITEM("Search > Advanced Search… [Ctrl+Shift+A]"), EXP, "SEARCH-046"),
    "search box|search function smaller than": P(MENU_ITEM("Search > Advanced Search… [Ctrl+Shift+A]"), EXP, "SEARCH-046"),
    "search box|search function larger than": P(MENU_ITEM("Search > Advanced Search… [Ctrl+Shift+A]"), EXP, "SEARCH-046"),
    "search box|search function property search": A("SEARCH-063", "No property picker; a property function can only be typed."),
    "search box|complete word": A("UI-056"), "search box|edit term": A("UI-026"),
    # ---- result list
    "result list|focus window": S("UI-001"), "result list|focus": F("UI-027"),
    "result list|autofit columns": A("RESULTS-004"), "result list|autofit columns to window": A("RESULTS-004"),
    "result list|focus most run": A("RESULTS-018"), "result list|focus last run": A("RESULTS-018"),
    "result list|add column": A("RESULTS-003"), "result list|organize columns": A("RESULTS-003"),
    "result list|focus next column": A("RESULTS-016"), "result list|focus prev column": A("RESULTS-016"),
    "result list|toggle last removed column": A("RESULTS-003"), "result list|restore recently removed column": A("RESULTS-003"),
    "result list|focus prev selected": A("RESULTS-027"), "result list|focus next selected": A("RESULTS-027"),
    "result list|copy column value": A("RESULTS-030"), "result list|copy json": A("RESULTS-028"),
    "result list|reset columns": P("Reset Columns in the column header context menu (SearchResultsDataView.xaml.cs:296-317)", EXP, "RESULTS-003"),
    "result list|select focus": A("RESULTS-016", "Space toggles the preview instead of the selection."), "result list|toggle focus selection": A("RESULTS-016"),
    "result list|select random": A("RESULTS-018"),
    "result list|hot item search property": A("SEARCH-063"),
    "result list|parent folder search in everything": A("ACTION-028"),
    # ---- other
    "other|toolbar": S("UI-033"), "other|filter": S("UI-035"), "other|results header": S("RESULTS-003"), "other|menubar": S("UI-015"),
    "other|treeview": S("UI-034"), "other|treeview subfolders checkbox": S("UI-034"),
    "other|left sidebar divider": S("UI-035"), "other|right sidebar divider": S("UI-035"), "other|vert scrollbar": S("UI-001"),
    "other|horz scrollbar": S("UI-001"), "other|scrollbar corner": S("UI-001"), "other|treeview pane": S("UI-034"),
    "other|treeview panebar": S("UI-034"), "other|pane close button": S("UI-035"), "other|tab left button": S("UI-003"),
    "other|complete word border": S("UI-056"), "other|complete word listbox": S("UI-056"),
    "other|bookmark organize": F("BOOKMARK-003"), "other|bookmark select": F("BOOKMARK-002"),
    "other|bookmark next": F("BOOKMARK-002"), "other|bookmark prev": F("BOOKMARK-002"),
    "other|bookmark context menu command": F("BOOKMARK-002"), "other|bookmark start": V("BOOKMARK-002"),
    "other|shell context menu start": V("ACTION-015"),
    "other|filter start": V("SEARCH-056"), "other|filter allow mod toggle start": V("SEARCH-056"), "other|tab start": V("UI-003"),
    "other|cancel action": B("UI-001"), "other|cancel index": B("SETTINGS-046"), "other|cancel content request": B("SEARCH-050"),
    "other|cancel property request": B("PROPERTY-016"), "other|cancel sort": B("RESULTS-009"), "other|cancel fd request": B("SETTINGS-046"),
    "other|cancel read extended info": B("RESULTS-020"), "other|cancel rescan": B("SETTINGS-035"),
    # ---- folders sidebar
    "folders|sidebar divider": S("UI-034"),
    "folders|sidebar explore path from clipboard": A("UI-034"),
    # ---- tab control
    "tabcontrol|context menu close": A("UI-003"), "tabcontrol|context menu new": A("UI-003"), "tabcontrol|context menu dupe": A("UI-003"),
    "tabcontrol|context menu close other tabs": A("UI-003"), "tabcontrol|context menu close tabs to left": A("UI-003"),
    "tabcontrol|context menu close tabs to right": A("UI-003"), "tabcontrol|duplicate tab": A("UI-003"),
    "tabcontrol|close other tabs": A("UI-003"), "tabcontrol|close tabs to left": A("UI-003"), "tabcontrol|close tabs to right": A("UI-003"),
    # ---- status, findbar, tray, filters, preview
    "status|index progress": S("UI-031"), "status|content match progress": S("UI-031"), "status|property request progress": S("UI-031"),
    "status|sort progress": S("UI-031"), "status|index property progress": S("UI-031"), "status|index property paused progress": S("UI-031"),
    "status|fd request progress": S("UI-031"), "status|read extended info progress": S("UI-031"), "status|busy progress": S("UI-031"),
    "findbar|search edit": S("SEARCH-048"), "findbar|prev button": S("SEARCH-048"), "findbar|next button": S("SEARCH-048"),
    "findbar|highlight all checkbox": S("SEARCH-048"), "findbar|match wholewords checkbox": S("SEARCH-048"), "findbar|close button": S("SEARCH-048"),
    "tray|connect to etp server": B("SETTINGS-054"), "tray|options": P("Settings (EverythingToolbar.Launcher/TrayIcon.cs:14-37)", TRAY, "SETTINGS-001"),
    "tray|exit": P("Quit (EverythingToolbar.Launcher/TrayIcon.cs:36-37)", TRAY, "UI-046"),
    "tray|toggle search window": P("Open search window (EverythingToolbar.Launcher/TrayIcon.cs:14); global hotkey", TRAY, "UI-030"),
    "tray|editor": A("UI-049"),
    "tray|open filelist": D(MENU_ITEM("Tools > Open File List in Everything…"), EXP, "ACTION-019"),
    "filters|sidebar": S("UI-035"), "filters|sidebar divider": S("UI-035"), "filters|sidebar pane": S("UI-035"),
    "filters|sidebar edit": F("SEARCH-056"), "filters|sidebar copy": F("SEARCH-056"), "filters|sidebar delete": F("SEARCH-056"),
    "preview|divider": S("UI-037"), "preview|pane": S("UI-037"), "preview|focus": F("UI-037"),
}

# Everything's Options tabs, one registry feature each
OPTIONS_TAB = {"general": "SETTINGS-001", "ui": "SETTINGS-002", "home": "SETTINGS-003", "search": "SETTINGS-004", "results": "SETTINGS-005",
               "view": "SETTINGS-006", "fonts and colors": "SETTINGS-008", "keyboard": "SETTINGS-009", "history": "SETTINGS-010",
               "indexes": "SETTINGS-011", "fat": "SETTINGS-012", "ntfs": "SETTINGS-013", "refs": "SETTINGS-014", "remote": "SETTINGS-015",
               "folders": "SETTINGS-016", "filelists": "SETTINGS-017", "network index": "SETTINGS-018", "properties": "SETTINGS-019",
               "content": "SETTINGS-041", "exclude": "SETTINGS-020", "plugins": "SETTINGS-021", "advanced": "SETTINGS-022"}
for _tab, _fid in OPTIONS_TAB.items():
    OVERRIDES["tools|options %s" % _tab] = F(_fid)

# Search-box menu entries that insert a documented function or modifier: the toolbar reaches them by typing
for _m in ("match case", "match diacritics", "match whole words", "match path", "match prefix", "match suffix", "ignore punctuation",
           "ignore whitespace", "regex"):
    OVERRIDES["search box|search modifier %s" % _m] = P("Typed modifier; SearchBox context menu toggle", BOTH, "SEARCH-037")
    OVERRIDES["search box|search modifier no %s" % _m] = P("Typed modifier", BOTH, "SEARCH-037")
for _op, _fid in (("and", "SEARCH-001"), ("or", "SEARCH-002"), ("not", "SEARCH-003"), ("group", "SEARCH-004"), ("quote", "SEARCH-005")):
    OVERRIDES["search box|search operator %s" % _op] = D("Typed operator passed to Everything", BOTH, _fid)
for _p, _fid in (("name", "PROPERTY-001"), ("path", "PROPERTY-002"), ("size", "PROPERTY-005"), ("extension", "PROPERTY-003"),
                 ("type", "PROPERTY-004"), ("date modified", "PROPERTY-006"), ("date created", "PROPERTY-007"), ("attributes", "PROPERTY-009"),
                 ("run count", "PROPERTY-010"), ("date accessed", "PROPERTY-008"), ("date run", "PROPERTY-010"),
                 ("file list filename", "PROPERTY-011"), ("date recently changed", "PROPERTY-010")):
    OVERRIDES["search box|add search for %s" % _p] = A("SEARCH-033", "No command appends a property function to the search; the Advanced Search dialog covers size and dates only.")

# Result-list navigation keys of the toolbar (SearchCommands.cs:33-136, SearchCommands.cs:108)
_NAV = ("down", "up", "page up", "page down", "start", "end", "scroll left", "scroll right", "scroll page left", "scroll page right",
        "scroll up", "scroll down", "scroll page up", "scroll page down", "scroll top", "scroll bottom", "left extend", "right extend")
for _n in _NAV:
    OVERRIDES.setdefault("result list|%s" % _n, P(KEYS("Arrow, Page, Home and End keys (SearchCommands.cs:108)"), BOTH, "UI-027"))
for _n in ("down extend", "up extend", "page up extend", "page down extend", "start extend", "end extend", "focus down extend",
           "focus up extend", "focus page up extend", "focus page down extend", "focus start extend", "focus end extend",
           "focus left extend", "focus right extend", "focus prev item extend", "focus next item extend", "prev item extend", "next item extend",
           "select focus extend", "toggle focus selection extend"):
    OVERRIDES.setdefault("result list|%s" % _n, P(KEYS("Shift plus the navigation keys; SelectionMode=Extended"), EXP, "UI-027", "Extended selection exists in the expanded window; the compact popup selects one item."))
for _n in ("focus down", "focus up", "focus page up", "focus page down", "focus start", "focus end", "focus prev item", "focus next item"):
    OVERRIDES.setdefault("result list|%s" % _n, P(KEYS("Arrow, Page, Home and End keys (SearchCommands.cs:108)"), BOTH, "UI-027"))
for _n in ("remove column by pos start", "size column to fit by pos start", "sort column by pos start", "sort by property start",
           "toggle property column start", "size property column to fit start", "find column duplicates by pos start", "search column by pos start",
           "find column not distinct by pos start", "find column distinct by pos start", "find column unique by pos start",
           "toggle <property> column", "size <property> column to fit", "toggle indexed property column first", "sort indexed property first",
           "toggle user property column first"):
    OVERRIDES.setdefault("result list|%s" % _n, V("RESULTS-030", "Positional or per-property variant of a column command."))
for _n in ("sort by <property>",):
    OVERRIDES.setdefault("result list|%s" % _n, P("Column header click (SearchResultsDataView.xaml.cs:271-289)", EXP, "RESULTS-005"))

# ---- corrections of automatic name matches and remaining commands
OVERRIDES.update({
    "file|open with open verb": V("ACTION-003"), "file|list copy tsv": A("RESULTS-028"),
    "file|open path": P("Ctrl+Enter; %s" % CTX("Open Path"), BOTH, "ACTION-002"),
    "file|cut": P("%s; Ctrl+X on the result list" % MENU_ITEM("Edit > Cut [Ctrl+X]"), EXP, "ACTION-007"),
    "file|copy": P("%s; Ctrl+C on the result list" % MENU_ITEM("Edit > Copy [Ctrl+C]"), EXP, "ACTION-007"),
    "file|paste": P("%s; Ctrl+V on the result list" % MENU_ITEM("Edit > Paste [Ctrl+V]"), EXP, "ACTION-007"),
    "file|run as": P(CTX("Run as admin"), COMP, "ACTION-027", "Compact popup only; the expanded window has the Windows shell context menu."),
    "file|new window": P(MENU_ITEM("File > New Window [Ctrl+N]"), EXP, "UI-002"),
    "file|new tab": P(MENU_ITEM("File > New Tab [Ctrl+T]"), EXP, "UI-003"), "file|close tab": P(MENU_ITEM("File > Close Tab [Ctrl+W]"), EXP, "UI-003"),
    "file|export": P(MENU_ITEM("File > Export… [Ctrl+S]"), EXP, "RESULTS-028"),
    "file|open path": P("Ctrl+Enter; %s" % CTX("Open Path"), BOTH, "ACTION-002"),
    "file|delete": P("%s; Delete key" % MENU_ITEM("Edit > Delete [Del]"), BOTH, "ACTION-008"),
    "file|copy full path and name": P(CTX("Copy Full Name to Clipboard"), COMP, "ACTION-006"),
    "file|copy path": P("%s; Ctrl+Shift+P" % MENU_ITEM("Edit > Copy Path [Ctrl+Shift+P]"), EXP, "ACTION-006"),
    "file|properties": P("Alt+Enter; %s" % CTX("Properties"), BOTH, "ACTION-004"),
    "file|copy name": P("%s; Ctrl+Shift+N" % MENU_ITEM("Edit > Copy Name [Ctrl+Shift+N]"), BOTH, "ACTION-005"),
    "search box|cut": P("Cut (SearchBox.xaml context menu); Ctrl+X", BOTH, "UI-026"),
    "search box|copy": P("Copy (SearchBox.xaml context menu); Ctrl+C", BOTH, "UI-026"),
    "search box|paste": P("Paste (SearchBox.xaml context menu); Ctrl+V", BOTH, "UI-026"),
    "search box|delete": F("UI-026"),
    "search box|add search for content": P(MENU_ITEM("Search > Advanced Search… [Ctrl+Shift+A]"), EXP, "SEARCH-046"),
    "search|type": A("SEARCH-033", "No command appends a property function to the search."),
    "findbar|match case checkbox": S("SEARCH-048"), "findbar|match diacritics checkbox": S("SEARCH-048"),
    "other|tab": V("UI-003"),
    "other|bookmark add": P(MENU_ITEM("Bookmarks > Add Bookmark… [Ctrl+D]"), EXP, "BOOKMARK-001"),
    "view|toggle preview": P(MENU_ITEM("View > Toggle Preview [Ctrl+P]"), EXP, "UI-037"),
    "view|toggle status bar": P(MENU_ITEM("View > Toggle Status Bar"), EXP, "UI-031"),
    "view|details": P(MENU_ITEM("View > Details"), EXP, "RESULTS-001"), "view|large icons": P(MENU_ITEM("View > Large icons"), EXP, "RESULTS-036"),
    "search|advanced search": P(MENU_ITEM("Search > Advanced Search… [Ctrl+Shift+A]"), EXP, "SEARCH-046"),
    "tray|new search window": P("Open search window (EverythingToolbar.Launcher/TrayIcon.cs:14)", TRAY, "UI-030"),
})
for _m in ("match case", "match whole word", "match path", "match diacritics", "match prefix", "match suffix", "ignore punctuation", "ignore whitespace"):
    OVERRIDES["search|toggle %s" % _m] = P("Toggle in the SearchBox context menu (SearchBox.xaml)", BOTH, "SEARCH-037")
for _p in ("name", "path", "size", "extension", "date modified", "date created", "attributes"):
    OVERRIDES["search|%s" % _p] = A("SEARCH-033", "No command appends a property function to the search.")
OVERRIDES["result list|hot item toggle select"] = F("RESULTS-016", "Mouse click selects; Ctrl+click toggles in the expanded window (WPF ListView extended selection).")
OVERRIDES["result list|hot item select"] = F("RESULTS-016")
OVERRIDES["result list|hot item deselect"] = F("RESULTS-016")
OVERRIDES["result list|hot item copy hot column value"] = A("RESULTS-030")
OVERRIDES["result list|hot item copy parent path"] = A("ACTION-006")
OVERRIDES["result list|parent folder omit"] = F("SEARCH-053")
OVERRIDES["result list|parent folder temporarily omit"] = F("SEARCH-054")
OVERRIDES["result list|parent folder rename"] = F("ACTION-010")
OVERRIDES["result list|parent folder explore in everything"] = F("ACTION-028")
OVERRIDES.update({
    "result list|hot item copy parent path with quotes": A("ACTION-006"),
    "result list|hot item parent folder copy full path": F("ACTION-006", "Copy the parent folder's full path; see ACTION-006."),
    "result list|parent folder copy full path": F("ACTION-006", "Copy the parent folder's full path; see ACTION-006."),
    "edit|advanced rename": P(MENU_ITEM("Tools > Advanced Rename…"), EXP, "ACTION-011"),
})
