using UnityEngine;

/// <summary>
/// Drives the first playable clicker-game prototype: resource HUD, wood and wool activities,
/// and the LumberCamp construction loop.
/// </summary>
[ExecuteAlways]
public sealed class ClickerGameController : MonoBehaviour
{
    private const float DesignWidth = 1280f;
    private const float DesignHeight = 720f;
    private const int StartingWoodCapacity = 50;
    private const int LumberCampWoodCost = 20;
    private const float WoodWobbleRequired = 180f;

    private enum Activity
    {
        Wood,
        Wool,
        LumberCamp
    }

    private Activity currentActivity = Activity.Wood;
    private bool buildMenuOpen;
    private bool lumberCampStarted;
    private bool lumberCampBuilt;
    private int lumberCampWood;
    private int wood;
    private int wool;
    private int stone = 10;
    private int cloth;
    private int money = 25;
    private int coal;
    private int clay = 5;
    private int iron;
    private int gold;
    private float woodWobbleDistance;
    private int lastHorizontalDirection;
    private Vector2 lastMouseDesignPosition;
    private string activityMessage = "Move your mouse left and right over the tree to gather wood.";
    private string lastHarvestMessage = string.Empty;
    private float lastHarvestMessageTime;
    private readonly bool[] sheepPartsShaved = new bool[5];

    private GUIStyle backgroundStyle;
    private GUIStyle panelStyle;
    private GUIStyle panelInsetStyle;
    private GUIStyle titleStyle;
    private GUIStyle subtitleStyle;
    private GUIStyle headingStyle;
    private GUIStyle bodyStyle;
    private GUIStyle smallStyle;
    private GUIStyle resourceLabelStyle;
    private GUIStyle resourceValueStyle;
    private GUIStyle tabStyle;
    private GUIStyle tabSelectedStyle;
    private GUIStyle primaryButtonStyle;
    private GUIStyle secondaryButtonStyle;
    private GUIStyle dangerButtonStyle;
    private GUIStyle invisibleButtonStyle;
    private GUIStyle progressBackgroundStyle;
    private GUIStyle progressFillStyle;
    private GUIStyle treeCanopyStyle;
    private GUIStyle treeCanopyDarkStyle;
    private GUIStyle treeTrunkStyle;
    private GUIStyle sheepStyle;
    private GUIStyle sheepShadeStyle;
    private GUIStyle sheepFaceStyle;
    private GUIStyle campStyle;
    private GUIStyle campRoofStyle;
    private Texture2D[] generatedTextures;

    private int WoodCapacity => lumberCampBuilt ? 200 : StartingWoodCapacity;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        lastMouseDesignPosition = GetDesignMousePosition();
    }

    private void Update()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        Vector2 mousePosition = GetDesignMousePosition();
        Vector2 mouseDelta = mousePosition - lastMouseDesignPosition;
        Rect treeRect = GetTreeRect();

        if (currentActivity == Activity.Wood && !buildMenuOpen && treeRect.Contains(mousePosition) && mouseDelta.sqrMagnitude > 1f)
        {
            float horizontalMovement = Mathf.Abs(mouseDelta.x);
            if (horizontalMovement > 1.5f)
            {
                int direction = mouseDelta.x > 0f ? 1 : -1;
                if (lastHorizontalDirection != 0 && direction != lastHorizontalDirection)
                {
                    woodWobbleDistance += 8f;
                }

                lastHorizontalDirection = direction;
            }

            woodWobbleDistance += mouseDelta.magnitude * 0.35f;
            if (woodWobbleDistance >= WoodWobbleRequired)
            {
                HarvestWood();
            }
        }
        else if (!treeRect.Contains(mousePosition))
        {
            lastHorizontalDirection = 0;
        }

        lastMouseDesignPosition = mousePosition;
    }

    private void OnGUI()
    {
        if (backgroundStyle == null)
        {
            CreateStyles();
        }

        GUI.matrix = GetDesignMatrix();
        DrawBackground();
        DrawHeader();
        DrawActivityTabs();
        DrawMainActivity();
        DrawResourcePanel();
        DrawFooter();
        if (buildMenuOpen)
        {
            DrawBuildMenu();
        }

        GUI.matrix = Matrix4x4.identity;
    }

    private void DrawBackground()
    {
        GUI.Box(new Rect(0f, 0f, DesignWidth, DesignHeight), GUIContent.none, backgroundStyle);
    }

    private void DrawHeader()
    {
        GUI.Box(new Rect(24f, 16f, 1232f, 70f), GUIContent.none, panelStyle);
        GUI.Label(new Rect(48f, 27f, 520f, 34f), "FRONTIER WORKS", titleStyle);
        GUI.Label(new Rect(48f, 60f, 700f, 20f), "A small settlement starts with one good click", subtitleStyle);
        GUI.Label(new Rect(930f, 30f, 290f, 26f), "DAY 01  •  SETTLEMENT 01", smallStyle);
    }

    private void DrawActivityTabs()
    {
        GUI.Label(new Rect(24f, 102f, 240f, 24f), "GATHERING FLOOR", headingStyle);
        if (GUI.Button(new Rect(270f, 98f, 128f, 42f), "WOOD", currentActivity == Activity.Wood ? tabSelectedStyle : tabStyle))
        {
            currentActivity = Activity.Wood;
            activityMessage = "Move your mouse left and right over the tree to gather wood.";
        }

        if (GUI.Button(new Rect(406f, 98f, 128f, 42f), "WOOL", currentActivity == Activity.Wool ? tabSelectedStyle : tabStyle))
        {
            currentActivity = Activity.Wool;
            activityMessage = "Click each highlighted part of the sheep once to shave it.";
        }

        if (lumberCampStarted && GUI.Button(new Rect(542f, 98f, 172f, 42f), "LUMBERCAMP", currentActivity == Activity.LumberCamp ? tabSelectedStyle : tabStyle))
        {
            currentActivity = Activity.LumberCamp;
            activityMessage = lumberCampBuilt ? "Your LumberCamp is operational." : "Click the LumberCamp to add one wood at a time.";
        }
    }

    private void DrawMainActivity()
    {
        Rect mainRect = new Rect(24f, 158f, 840f, 450f);
        GUI.Box(mainRect, GUIContent.none, panelStyle);
        if (currentActivity == Activity.Wood)
        {
            DrawWoodActivity(mainRect);
        }
        else if (currentActivity == Activity.Wool)
        {
            DrawWoolActivity(mainRect);
        }
        else
        {
            DrawLumberCampActivity(mainRect);
        }
    }

    private void DrawWoodActivity(Rect mainRect)
    {
        GUI.Label(new Rect(mainRect.x + 28f, mainRect.y + 22f, 500f, 32f), "WOODLAND EDGE", headingStyle);
        GUI.Label(new Rect(mainRect.x + 28f, mainRect.y + 54f, 680f, 24f), activityMessage, bodyStyle);

        Rect treeRect = GetTreeRect();
        GUI.Box(new Rect(treeRect.x + 46f, treeRect.y + 94f, 84f, 190f), GUIContent.none, treeTrunkStyle);
        GUI.Box(new Rect(treeRect.x + 17f, treeRect.y + 30f, 138f, 126f), GUIContent.none, treeCanopyDarkStyle);
        GUI.Box(new Rect(treeRect.x + 48f, treeRect.y + 4f, 144f, 132f), GUIContent.none, treeCanopyStyle);
        GUI.Box(new Rect(treeRect.x + 120f, treeRect.y + 42f, 136f, 130f), GUIContent.none, treeCanopyDarkStyle);
        GUI.Box(new Rect(treeRect.x + 95f, treeRect.y + 88f, 150f, 126f), GUIContent.none, treeCanopyStyle);
        GUI.Box(new Rect(treeRect.x + 8f, treeRect.y + 124f, 142f, 104f), GUIContent.none, treeCanopyStyle);
        GUI.Box(new Rect(treeRect.x + 143f, treeRect.y + 130f, 106f, 92f), GUIContent.none, treeCanopyDarkStyle);
        GUI.Label(new Rect(treeRect.x + 28f, treeRect.y + 220f, 220f, 28f), "WOBBLE THE TREE", headingStyle);

        DrawProgressBar(new Rect(mainRect.x + 80f, mainRect.y + 365f, 680f, 18f), woodWobbleDistance / WoodWobbleRequired, new Color(0.82f, 0.55f, 0.22f));
        GUI.Label(new Rect(mainRect.x + 80f, mainRect.y + 387f, 680f, 24f),
            $"Wobble distance  {Mathf.Min(woodWobbleDistance, WoodWobbleRequired):0}/{WoodWobbleRequired:0}   •   Storage {wood}/{WoodCapacity}", smallStyle);
        DrawHarvestMessage(mainRect);
    }

    private void DrawWoolActivity(Rect mainRect)
    {
        GUI.Label(new Rect(mainRect.x + 28f, mainRect.y + 22f, 500f, 32f), "SHEARING MEADOW", headingStyle);
        GUI.Label(new Rect(mainRect.x + 28f, mainRect.y + 54f, 680f, 24f), activityMessage, bodyStyle);

        Rect bodyRect = new Rect(mainRect.x + 300f, mainRect.y + 150f, 270f, 126f);
        if (!sheepPartsShaved[0] && GUI.Button(bodyRect, "BODY\n+ WOOL", secondaryButtonStyle))
        {
            HarvestSheepPart(0, "Body");
        }
        else
        {
            GUI.Box(bodyRect, sheepPartsShaved[0] ? "BODY SHAVED" : "BODY", sheepStyle);
        }

        Rect headRect = new Rect(mainRect.x + 548f, mainRect.y + 125f, 106f, 94f);
        if (!sheepPartsShaved[1] && GUI.Button(headRect, "HEAD", secondaryButtonStyle))
        {
            HarvestSheepPart(1, "Head");
        }
        else
        {
            GUI.Box(headRect, sheepPartsShaved[1] ? "SHAVED" : "HEAD", sheepFaceStyle);
        }

        Rect frontLegRect = new Rect(mainRect.x + 360f, mainRect.y + 270f, 54f, 112f);
        if (!sheepPartsShaved[2] && GUI.Button(frontLegRect, "LEG", secondaryButtonStyle))
        {
            HarvestSheepPart(2, "Front leg");
        }
        else
        {
            GUI.Box(frontLegRect, sheepPartsShaved[2] ? "" : "LEG", sheepShadeStyle);
        }

        Rect backLegRect = new Rect(mainRect.x + 490f, mainRect.y + 270f, 54f, 112f);
        if (!sheepPartsShaved[3] && GUI.Button(backLegRect, "LEG", secondaryButtonStyle))
        {
            HarvestSheepPart(3, "Back leg");
        }
        else
        {
            GUI.Box(backLegRect, sheepPartsShaved[3] ? "" : "LEG", sheepShadeStyle);
        }

        Rect tailRect = new Rect(mainRect.x + 262f, mainRect.y + 166f, 64f, 60f);
        if (!sheepPartsShaved[4] && GUI.Button(tailRect, "TAIL", secondaryButtonStyle))
        {
            HarvestSheepPart(4, "Tail");
        }
        else
        {
            GUI.Box(tailRect, sheepPartsShaved[4] ? "" : "TAIL", sheepShadeStyle);
        }

        int shavedParts = 0;
        for (int index = 0; index < sheepPartsShaved.Length; index++)
        {
            if (sheepPartsShaved[index])
            {
                shavedParts++;
            }
        }

        DrawProgressBar(new Rect(mainRect.x + 80f, mainRect.y + 365f, 680f, 18f), shavedParts / 5f, new Color(0.78f, 0.78f, 0.82f));
        GUI.Label(new Rect(mainRect.x + 80f, mainRect.y + 387f, 680f, 24f), $"Sheep shorn  {shavedParts}/5   •   Wool stored {wool}", smallStyle);
        DrawHarvestMessage(mainRect);
    }

    private void DrawLumberCampActivity(Rect mainRect)
    {
        GUI.Label(new Rect(mainRect.x + 28f, mainRect.y + 22f, 500f, 32f), "BUILD SITE", headingStyle);
        GUI.Label(new Rect(mainRect.x + 28f, mainRect.y + 54f, 680f, 24f), activityMessage, bodyStyle);

        Rect campRect = new Rect(mainRect.x + 250f, mainRect.y + 130f, 340f, 220f);
        GUI.Box(new Rect(campRect.x + 36f, campRect.y + 78f, 270f, 130f), GUIContent.none, campStyle);
        GUI.Box(new Rect(campRect.x + 18f, campRect.y + 38f, 306f, 76f), GUIContent.none, campRoofStyle);
        GUI.Label(new Rect(campRect.x + 103f, campRect.y + 122f, 140f, 34f), "LUMBER\nCAMP", headingStyle);
        if (!lumberCampBuilt)
        {
            Rect buildClickRect = new Rect(campRect.x + 60f, campRect.y + 162f, 220f, 48f);
            bool canBuild = wood > 0;
            GUI.enabled = canBuild;
            if (GUI.Button(buildClickRect, canBuild ? "CLICK TO ADD 1 WOOD" : "NEED WOOD", primaryButtonStyle))
            {
                AddWoodToLumberCamp();
            }
            GUI.enabled = true;
        }
        else
        {
            GUI.Label(new Rect(campRect.x + 67f, campRect.y + 166f, 230f, 30f), "OPERATIONAL", primaryButtonStyle);
        }

        DrawProgressBar(new Rect(mainRect.x + 80f, mainRect.y + 365f, 680f, 18f), lumberCampWood / (float)LumberCampWoodCost, new Color(0.47f, 0.29f, 0.14f));
        GUI.Label(new Rect(mainRect.x + 80f, mainRect.y + 387f, 680f, 24f),
            lumberCampBuilt ? "Construction complete   •   Wood storage increased to 200" : $"Construction wood  {lumberCampWood}/{LumberCampWoodCost}   •   Your wood {wood}/{WoodCapacity}", smallStyle);
        DrawHarvestMessage(mainRect);
    }

    private void DrawResourcePanel()
    {
        Rect panelRect = new Rect(888f, 158f, 368f, 450f);
        GUI.Box(panelRect, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panelRect.x + 24f, panelRect.y + 22f, 300f, 32f), "STOCKPILE", headingStyle);
        GUI.Label(new Rect(panelRect.x + 24f, panelRect.y + 54f, 300f, 22f), "Current settlement resources", bodyStyle);

        string[] names = { "WOOD", "WOOL", "STONE", "CLOTH", "MONEY", "COAL", "CLAY", "IRON", "GOLD" };
        int[] values = { wood, wool, stone, cloth, money, coal, clay, iron, gold };
        for (int index = 0; index < names.Length; index++)
        {
            float rowY = panelRect.y + 94f + index * 34f;
            GUI.Box(new Rect(panelRect.x + 20f, rowY, panelRect.width - 40f, 28f), GUIContent.none, panelInsetStyle);
            GUI.Label(new Rect(panelRect.x + 34f, rowY + 4f, 160f, 22f), names[index], resourceLabelStyle);
            GUI.Label(new Rect(panelRect.x + 235f, rowY + 4f, 70f, 22f), values[index].ToString(), resourceValueStyle);
        }

        GUI.Label(new Rect(panelRect.x + 24f, panelRect.y + 408f, 310f, 22f), $"Wood capacity  {WoodCapacity}", smallStyle);
    }

    private void DrawFooter()
    {
        GUI.Box(new Rect(24f, 622f, 1232f, 78f), GUIContent.none, panelStyle);
        if (GUI.Button(new Rect(48f, 636f, 216f, 50f), buildMenuOpen ? "CLOSE BUILD MENU" : "OPEN BUILD MENU", primaryButtonStyle))
        {
            buildMenuOpen = !buildMenuOpen;
        }

        string status = lumberCampBuilt ? "LumberCamp online — wood storage expanded." : lumberCampStarted ? "LumberCamp construction is active." : "No buildings active.";
        GUI.Label(new Rect(296f, 641f, 900f, 40f), status, bodyStyle);
    }

    private void DrawBuildMenu()
    {
        Rect menuRect = new Rect(48f, 440f, 792f, 150f);
        GUI.Box(menuRect, GUIContent.none, panelInsetStyle);
        GUI.Label(new Rect(menuRect.x + 20f, menuRect.y + 16f, 270f, 28f), "BUILDINGS", headingStyle);
        if (!lumberCampStarted)
        {
            GUI.Label(new Rect(menuRect.x + 20f, menuRect.y + 50f, 400f, 24f), "LumberCamp  •  expands wood storage", bodyStyle);
            if (GUI.Button(new Rect(menuRect.x + 555f, menuRect.y + 45f, 190f, 50f), "START BUILDING", primaryButtonStyle))
            {
                lumberCampStarted = true;
                currentActivity = Activity.LumberCamp;
                buildMenuOpen = false;
                activityMessage = "Click the LumberCamp to add one wood at a time.";
            }
        }
        else if (!lumberCampBuilt)
        {
            GUI.Label(new Rect(menuRect.x + 20f, menuRect.y + 50f, 500f, 24f), "LumberCamp  •  under construction", bodyStyle);
            GUI.Label(new Rect(menuRect.x + 20f, menuRect.y + 78f, 500f, 24f), $"Needs {LumberCampWoodCost} wood. Open the build site to contribute.", smallStyle);
            if (GUI.Button(new Rect(menuRect.x + 555f, menuRect.y + 45f, 190f, 50f), "OPEN BUILD SITE", secondaryButtonStyle))
            {
                currentActivity = Activity.LumberCamp;
                buildMenuOpen = false;
            }
        }
        else
        {
            GUI.Label(new Rect(menuRect.x + 20f, menuRect.y + 50f, 500f, 24f), "LumberCamp  •  operational", bodyStyle);
            GUI.Label(new Rect(menuRect.x + 20f, menuRect.y + 78f, 500f, 24f), "Wood capacity increased from 50 to 200.", smallStyle);
        }
    }

    private void DrawProgressBar(Rect rect, float progress, Color fillColor)
    {
        GUI.Box(rect, GUIContent.none, progressBackgroundStyle);
        GUI.color = fillColor;
        GUI.Box(new Rect(rect.x + 2f, rect.y + 2f, (rect.width - 4f) * Mathf.Clamp01(progress), rect.height - 4f), GUIContent.none, progressFillStyle);
        GUI.color = Color.white;
    }

    private void DrawHarvestMessage(Rect mainRect)
    {
        if (Time.time - lastHarvestMessageTime < 3f && !string.IsNullOrEmpty(lastHarvestMessage))
        {
            GUI.Label(new Rect(mainRect.x + 80f, mainRect.y + 414f, 680f, 24f), lastHarvestMessage, subtitleStyle);
        }
    }

    private void HarvestWood()
    {
        woodWobbleDistance = 0f;
        lastHorizontalDirection = 0;
        if (wood < WoodCapacity)
        {
            wood++;
            lastHarvestMessage = "+1 Wood gathered";
            lastHarvestMessageTime = Time.time;
        }
        else
        {
            lastHarvestMessage = "Wood storage is full — build the LumberCamp for more space";
            lastHarvestMessageTime = Time.time;
        }
    }

    private void HarvestSheepPart(int partIndex, string partName)
    {
        sheepPartsShaved[partIndex] = true;
        wool++;
        lastHarvestMessage = $"+1 Wool from the sheep's {partName.ToLowerInvariant()}";
        lastHarvestMessageTime = Time.time;
        bool allPartsShaved = true;
        for (int index = 0; index < sheepPartsShaved.Length; index++)
        {
            if (!sheepPartsShaved[index])
            {
                allPartsShaved = false;
                break;
            }
        }

        if (allPartsShaved)
        {
            activityMessage = "Sheep fully shorn. A fresh sheep will be ready next cycle.";
            for (int index = 0; index < sheepPartsShaved.Length; index++)
            {
                sheepPartsShaved[index] = false;
            }
        }
    }

    private void AddWoodToLumberCamp()
    {
        if (lumberCampBuilt || wood <= 0)
        {
            return;
        }

        wood--;
        lumberCampWood++;
        lastHarvestMessage = "-1 Wood delivered to the LumberCamp";
        lastHarvestMessageTime = Time.time;
        if (lumberCampWood >= LumberCampWoodCost)
        {
            lumberCampBuilt = true;
            activityMessage = "Your LumberCamp is operational.";
            lastHarvestMessage = "LumberCamp complete — wood capacity increased";
        }
    }

    private Rect GetTreeRect()
    {
        return new Rect(300f, 210f, 300f, 330f);
    }

    private Vector2 GetDesignMousePosition()
    {
        float scale = GetDesignScale();
        Vector2 topLeftScreenPosition = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        return new Vector2((topLeftScreenPosition.x - GetDesignOffsetX()) / scale, (topLeftScreenPosition.y - GetDesignOffsetY()) / scale);
    }

    private Matrix4x4 GetDesignMatrix()
    {
        float scale = GetDesignScale();
        return Matrix4x4.TRS(new Vector3(GetDesignOffsetX(), GetDesignOffsetY(), 0f), Quaternion.identity, new Vector3(scale, scale, 1f));
    }

    private float GetDesignScale()
    {
        return Mathf.Min(Screen.width / DesignWidth, Screen.height / DesignHeight);
    }

    private float GetDesignOffsetX()
    {
        return (Screen.width - DesignWidth * GetDesignScale()) * 0.5f;
    }

    private float GetDesignOffsetY()
    {
        return (Screen.height - DesignHeight * GetDesignScale()) * 0.5f;
    }

    private void CreateStyles()
    {
        Color background = new Color(0.055f, 0.071f, 0.086f);
        Color panel = new Color(0.10f, 0.125f, 0.14f);
        Color inset = new Color(0.075f, 0.095f, 0.108f);
        Color text = new Color(0.91f, 0.9f, 0.84f);
        Color muted = new Color(0.58f, 0.63f, 0.62f);
        Color accent = new Color(0.84f, 0.58f, 0.25f);
        Color accentDark = new Color(0.55f, 0.32f, 0.13f);

        backgroundStyle = CreateStyle(background, text, 16, FontStyle.Normal, TextAnchor.MiddleLeft);
        panelStyle = CreateStyle(panel, text, 16, FontStyle.Normal, TextAnchor.MiddleLeft);
        panelInsetStyle = CreateStyle(inset, text, 16, FontStyle.Normal, TextAnchor.MiddleLeft);
        titleStyle = CreateStyle(panel, text, 26, FontStyle.Bold, TextAnchor.MiddleLeft);
        subtitleStyle = CreateStyle(panel, muted, 15, FontStyle.Normal, TextAnchor.MiddleLeft);
        headingStyle = CreateStyle(panel, text, 18, FontStyle.Bold, TextAnchor.MiddleLeft);
        bodyStyle = CreateStyle(panel, muted, 15, FontStyle.Normal, TextAnchor.MiddleLeft);
        smallStyle = CreateStyle(panel, muted, 13, FontStyle.Normal, TextAnchor.MiddleLeft);
        resourceLabelStyle = CreateStyle(inset, muted, 14, FontStyle.Bold, TextAnchor.MiddleLeft);
        resourceValueStyle = CreateStyle(inset, text, 16, FontStyle.Bold, TextAnchor.MiddleRight);
        tabStyle = CreateButtonStyle(inset, panel, text, 14);
        tabSelectedStyle = CreateButtonStyle(accentDark, accent, text, 14);
        primaryButtonStyle = CreateButtonStyle(accentDark, accent, text, 14);
        secondaryButtonStyle = CreateButtonStyle(panel, accentDark, text, 13);
        dangerButtonStyle = CreateButtonStyle(new Color(0.28f, 0.13f, 0.12f), new Color(0.4f, 0.17f, 0.14f), text, 13);
        invisibleButtonStyle = CreateButtonStyle(new Color(0f, 0f, 0f, 0f), new Color(0f, 0f, 0f, 0f), text, 13);
        progressBackgroundStyle = CreateStyle(new Color(0.035f, 0.045f, 0.05f), text, 12, FontStyle.Normal, TextAnchor.MiddleLeft);
        progressFillStyle = CreateStyle(accent, text, 12, FontStyle.Normal, TextAnchor.MiddleLeft);
        treeCanopyStyle = CreateStyle(new Color(0.19f, 0.38f, 0.22f), text, 12, FontStyle.Normal, TextAnchor.MiddleCenter);
        treeCanopyDarkStyle = CreateStyle(new Color(0.11f, 0.26f, 0.16f), text, 12, FontStyle.Normal, TextAnchor.MiddleCenter);
        treeTrunkStyle = CreateStyle(new Color(0.36f, 0.2f, 0.11f), text, 12, FontStyle.Normal, TextAnchor.MiddleCenter);
        sheepStyle = CreateStyle(new Color(0.74f, 0.75f, 0.72f), new Color(0.12f, 0.14f, 0.15f), 13, FontStyle.Bold, TextAnchor.MiddleCenter);
        sheepShadeStyle = CreateStyle(new Color(0.42f, 0.45f, 0.43f), text, 11, FontStyle.Bold, TextAnchor.MiddleCenter);
        sheepFaceStyle = CreateStyle(new Color(0.25f, 0.27f, 0.28f), text, 12, FontStyle.Bold, TextAnchor.MiddleCenter);
        campStyle = CreateStyle(new Color(0.43f, 0.26f, 0.14f), text, 13, FontStyle.Bold, TextAnchor.MiddleCenter);
        campRoofStyle = CreateStyle(new Color(0.26f, 0.16f, 0.12f), text, 13, FontStyle.Bold, TextAnchor.MiddleCenter);
    }

    private GUIStyle CreateStyle(Color backgroundColor, Color textColor, int fontSize, FontStyle fontStyle, TextAnchor alignment)
    {
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.normal.background = CreateTexture(backgroundColor);
        style.normal.textColor = textColor;
        style.fontSize = fontSize;
        style.fontStyle = fontStyle;
        style.alignment = alignment;
        style.padding = new RectOffset(8, 8, 4, 4);
        return style;
    }

    private GUIStyle CreateButtonStyle(Color normalColor, Color hoverColor, Color textColor, int fontSize)
    {
        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.normal.background = CreateTexture(normalColor);
        style.hover.background = CreateTexture(hoverColor);
        style.active.background = CreateTexture(hoverColor);
        style.normal.textColor = textColor;
        style.hover.textColor = Color.white;
        style.active.textColor = Color.white;
        style.fontSize = fontSize;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.wordWrap = true;
        style.padding = new RectOffset(8, 8, 4, 4);
        return style;
    }

    private Texture2D CreateTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        generatedTextures = AddTexture(generatedTextures, texture);
        return texture;
    }

    private Texture2D[] AddTexture(Texture2D[] textures, Texture2D texture)
    {
        int currentLength = textures == null ? 0 : textures.Length;
        Texture2D[] expanded = new Texture2D[currentLength + 1];
        if (textures != null)
        {
            for (int index = 0; index < textures.Length; index++)
            {
                expanded[index] = textures[index];
            }
        }

        expanded[currentLength] = texture;
        return expanded;
    }

    private void OnDestroy()
    {
        if (generatedTextures == null)
        {
            return;
        }

        for (int index = 0; index < generatedTextures.Length; index++)
        {
            if (generatedTextures[index] != null)
            {
                Destroy(generatedTextures[index]);
            }
        }
    }
}
