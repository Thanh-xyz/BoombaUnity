#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P17FinalPolishBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string StarOnPath = "Assets/BoomBaAssets/UI_Original/roomscene/star_1.png";
        private const string StarOffPath = "Assets/BoomBaAssets/UI_Original/roomscene/star_0.png";
        private const string BombIconPath = "Assets/BoomBaAssets/UI_Original/common/icon/bom.png";

        [MenuItem("BoomBa/P17/Apply Final Visual & Layout Polish")]
        public static void ApplyAll()
        {
            PolishLobbyScene();
            PolishBattleScene();
            // Re-open LobbyScene so Editor stays on LobbyScene
            EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P17Builder] Applied Final Visual & Layout Polish to LobbyScene and BattleScene!");
        }

        private static void PolishLobbyScene()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby == null)
            {
                Debug.LogWarning("[P17Builder] LobbySceneController not found!");
                return;
            }

            // 1. TopInfoBar: shift playerNameText right so it never touches BackToLogin arrow
            if (lobby.playerNameText != null)
            {
                var rt = lobby.playerNameText.rectTransform;
                rt.anchoredPosition = new Vector2(-335f, rt.anchoredPosition.y);
            }

            // 2. Left Dock (x = -548, 150x36, step 44px)
            PlaceButton(lobby.dailyRewardButton, new Vector2(-548f, 215f), new Vector2(150f, 36f), "QUÀ 7 NGÀY", 14);
            PlaceButton(lobby.missionButton, new Vector2(-548f, 171f), new Vector2(150f, 36f), "NHIỆM VỤ", 14);
            PlaceButton(lobby.mailButton, new Vector2(-548f, 127f), new Vector2(150f, 36f), "HỘP THƯ", 14);
            if (lobby.mailRedDot != null)
            {
                var dRt = lobby.mailRedDot.GetComponent<RectTransform>();
                if (dRt != null) dRt.anchoredPosition = new Vector2(66f, 13f);
            }
            if (lobby.missionRedDot != null)
            {
                var dRt = lobby.missionRedDot.GetComponent<RectTransform>();
                if (dRt != null) dRt.anchoredPosition = new Vector2(66f, 13f);
            }
            PlaceButton(lobby.vipButton, new Vector2(-548f, 83f), new Vector2(150f, 36f), "QUYỀN LỢI VIP", 13);
            PlaceButton(lobby.settingsButton, new Vector2(-548f, 39f), new Vector2(150f, 36f), "CÀI ĐẶT", 14);
            PlaceButton(lobby.musicToggleButton, new Vector2(-586f, -10f), new Vector2(72f, 34f), null, 12);
            PlaceButton(lobby.sfxToggleButton, new Vector2(-510f, -10f), new Vector2(72f, 34f), null, 12);

            // 3. Bottom Horizontal Dock (y = -322, 120x38, 9 buttons evenly spaced from -496 to +496)
            Button[] bottomDock =
            {
                lobby.luckyBoxButton,
                lobby.luckySpinButton,
                lobby.slotMachineButton,
                lobby.shopButton,
                lobby.craftButton,
                lobby.gadgetButton,
                lobby.petFoodButton,
                lobby.cosmeticButton,
                lobby.worldBossButton
            };
            string[] bottomLabels =
            {
                "RƯƠNG", "VÒNG QUAY", "SLOT", "CỬA HÀNG", "CHẾ TẠO",
                "PHỤ KIỆN", "PET ĂN", "THỜI TRANG", "BOSS TG"
            };
            for (int i = 0; i < bottomDock.Length; i++)
            {
                float x = -496f + i * 124f;
                PlaceButton(bottomDock[i], new Vector2(x, -322f), new Vector2(120f, 38f), bottomLabels[i], 13);
            }

            // 4. Center-Left Hero/Pet/Bomb Spine anchors & Pedestal
            if (lobby.heroPreviewSpine != null)
                lobby.heroPreviewSpine.transform.position = new Vector3(-2.8f, -0.35f, 0f);
            if (lobby.petPreviewSpine != null)
                lobby.petPreviewSpine.transform.position = new Vector3(-4.2f, 0.25f, 0f);
            if (lobby.bombPreviewSpine != null)
                lobby.bombPreviewSpine.transform.position = new Vector3(-1.6f, -0.85f, 0f);

            var allImages = Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var im in allImages)
            {
                if (im.sprite != null && im.sprite.name.Contains("bgr_char"))
                {
                    im.rectTransform.anchoredPosition = new Vector2(-245f, -5f);
                }
            }

            // 5. Right Main Menu Column (x = +340, 5 buttons that hide cleanly via SetMainMenuVisible)
            PlaceButton(lobby.equipButton, new Vector2(340f, 170f), new Vector2(260f, 54f), null, 20);
            PlaceButton(lobby.upgradeButton, new Vector2(340f, 102f), new Vector2(260f, 54f), null, 20);
            PlaceButton(lobby.mapSelectButton, new Vector2(340f, 34f), new Vector2(260f, 54f), null, 20);
            PlaceButton(lobby.campaignButton, new Vector2(340f, -34f), new Vector2(260f, 54f), "CHIẾN DỊCH PvE", 19);
            PlaceButton(lobby.enterBattleButton, new Vector2(340f, -130f), new Vector2(280f, 68f), null, 24);

            // 6. Standardize all Sub-Panels to (210, -10) and size (740, 480) so Bottom Dock (y=-322) is never covered
            Component[] panels =
            {
                lobby.equipPanel, lobby.upgradePanel, lobby.dailyRewardPanel, lobby.campaignPanel,
                lobby.luckyBoxPanel, lobby.luckySpinPanel, lobby.gadgetPanel, lobby.petFoodPanel,
                lobby.vipPanel, lobby.missionPanel, lobby.craftPanel, lobby.slotMachinePanel,
                lobby.shopPanel, lobby.cosmeticPanel, lobby.worldBossPanel, lobby.mailPanel,
                lobby.settingsPanel, lobby.mapSelectPanel
            };
            foreach (var p in panels)
            {
                if (p == null) continue;
                var rt = p.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchoredPosition = new Vector2(210f, -10f);
                    rt.sizeDelta = new Vector2(740f, 480f);
                }
                // Keep close button neatly inside top-right corner of the 740x480 panel
                var btns = p.GetComponentsInChildren<Button>(true);
                foreach (var b in btns)
                {
                    if (b.name.IndexOf("Close", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        var brt = b.GetComponent<RectTransform>();
                        if (brt != null) brt.anchoredPosition = new Vector2(332f, 210f);
                    }
                }
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
        }

        private static void PolishBattleScene()
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var hud = Object.FindFirstObjectByType<BattleHUD>();
            if (hud == null)
            {
                Debug.LogWarning("[P17Builder] BattleHUD not found!");
                return;
            }

            // 1. EndGamePanel: assign real star_1 / star_0 sprites + horizontal Restart & Lobby buttons
            Sprite starOn = AssetDatabase.LoadAssetAtPath<Sprite>(StarOnPath);
            Sprite starOff = AssetDatabase.LoadAssetAtPath<Sprite>(StarOffPath);
            hud.starOnSprite = starOn;
            hud.starOffSprite = starOff;

            if (hud.starIcons != null)
            {
                for (int i = 0; i < hud.starIcons.Length; i++)
                {
                    if (hud.starIcons[i] == null) continue;
                    if (starOn != null) hud.starIcons[i].sprite = starOn;
                    hud.starIcons[i].preserveAspect = true;
                    hud.starIcons[i].color = Color.white;
                    hud.starIcons[i].rectTransform.sizeDelta = new Vector2(68f, 68f);
                    hud.starIcons[i].rectTransform.anchoredPosition = new Vector2(-85f + i * 85f, 35f);
                }
            }

            if (hud.restartButton != null && hud.endLobbyButton != null)
            {
                Transform commonParent = hud.endLobbyButton.transform.parent;
                if (commonParent != null && hud.restartButton.transform.parent != commonParent)
                    hud.restartButton.transform.SetParent(commonParent, false);

                var rRt = hud.restartButton.GetComponent<RectTransform>();
                rRt.anchorMin = rRt.anchorMax = new Vector2(0.5f, 0.5f);
                rRt.anchoredPosition = new Vector2(-125f, -110f);
                rRt.sizeDelta = new Vector2(210f, 56f);

                var lRt = hud.endLobbyButton.GetComponent<RectTransform>();
                lRt.anchorMin = lRt.anchorMax = new Vector2(0.5f, 0.5f);
                lRt.anchoredPosition = new Vector2(125f, -110f);
                lRt.sizeDelta = new Vector2(210f, 56f);
            }

            // 2. BombButton (SPACE): use transparent bom.png icon and eliminate any black square child
            Sprite bomSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BombIconPath);
            if (hud.bombButton != null && bomSprite != null)
            {
                var childImgs = hud.bombButton.GetComponentsInChildren<Image>(true);
                bool replacedIcon = false;
                foreach (var ci in childImgs)
                {
                    if (ci.gameObject == hud.bombButton.gameObject) continue;
                    // Skip small badge backgrounds (e.g., key label circle)
                    if (ci.rectTransform.sizeDelta.x >= 45f)
                    {
                        ci.sprite = bomSprite;
                        ci.preserveAspect = true;
                        ci.color = Color.white;
                        replacedIcon = true;
                    }
                }
                if (!replacedIcon)
                {
                    var iconGo = new GameObject("BombIcon");
                    iconGo.transform.SetParent(hud.bombButton.transform, false);
                    var irt = iconGo.AddComponent<RectTransform>();
                    irt.anchoredPosition = Vector2.zero;
                    irt.sizeDelta = new Vector2(64f, 64f);
                    var iImg = iconGo.AddComponent<Image>();
                    iImg.sprite = bomSprite;
                    iImg.preserveAspect = true;
                    iImg.raycastTarget = false;
                }
            }

            // 3. Shift Z (skillButton) and X (petSkillButton) right +95px so 13x13 map edge is 100% clear
            ShiftSkillButtonRight(hud.skillButton, 95f, 560f);
            ShiftSkillButtonRight(hud.petSkillButton, 95f, 560f);

            EditorUtility.SetDirty(hud);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static void ShiftSkillButtonRight(Button btn, float deltaX, float maxX)
        {
            if (btn == null) return;
            var rt = btn.GetComponent<RectTransform>();
            if (rt == null) return;
            // Idempotent check: only shift if currently to the left of threshold
            if (rt.anchoredPosition.x < 460f)
            {
                rt.anchoredPosition = new Vector2(Mathf.Min(maxX, rt.anchoredPosition.x + deltaX), rt.anchoredPosition.y);
            }
        }

        private static void PlaceButton(Button btn, Vector2 pos, Vector2 size, string labelOverride, int fontSize)
        {
            if (btn == null) return;
            var rt = btn.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = pos;
                rt.sizeDelta = size;
            }
            var txt = btn.GetComponentInChildren<Text>(true);
            if (txt != null)
            {
                if (!string.IsNullOrEmpty(labelOverride)) txt.text = labelOverride;
                txt.fontSize = fontSize;
                txt.rectTransform.sizeDelta = size - new Vector2(8f, 4f);
            }
        }
    }
}
#endif
