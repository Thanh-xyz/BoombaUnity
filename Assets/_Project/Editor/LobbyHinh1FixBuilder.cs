#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class LobbyHinh1FixBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";

        private static readonly string[] MisplacedButtons =
        {
            "VS02_BtnClan",
            "VS03_BtnFriends",
            "VS04_BtnEvent",
            "VS04_BtnFirstRecharge",
            "VS04_BtnQuickMenu"
        };

        [MenuItem("BoomBa/Fix/Apply Lobby Hinh1 Bottom Bar Fix 01")]
        public static void ApplyLobbyHinh1Fix01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[LOBBY_FIX_01] Stop Play Mode before running LobbyHinh1FixBuilder!");
                return;
            }

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>(FindObjectsInactive.Include);
            if (lobby == null)
            {
                Debug.LogError("[LOBBY_FIX_01] Missing LobbySceneController!");
                return;
            }

            // 1. Remove the 5 misplaced bottom-left buttons
            int removedCount = 0;
            foreach (string btnName in MisplacedButtons)
            {
                var found = FindByNameRecursive(btnName);
                if (found != null)
                {
                    UnityEngine.Object.DestroyImmediate(found.gameObject);
                    removedCount++;
                }
            }

            // 2. Restore BottomChatBox to exact Hinh_1.png coordinates
            var chatBox = FindByNameRecursive("BottomChatBox");
            if (chatBox != null)
            {
                var rt = chatBox.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchoredPosition = new Vector2(-335f, -285f);
                    rt.sizeDelta = new Vector2(550f, 88f);
                    EditorUtility.SetDirty(rt);
                }
            }

            // 3. Fix labels: right slot 3 (clan.png) -> "Bang hội", left slot 3 -> "Sự kiện"
            if (lobby.mailButton != null)
            {
                var txt = lobby.mailButton.GetComponentInChildren<Text>(true);
                if (txt != null) { txt.text = "Bang hội"; EditorUtility.SetDirty(txt); }
            }
            if (lobby.slotMachineButton != null)
            {
                var txt = lobby.slotMachineButton.GetComponentInChildren<Text>(true);
                if (txt != null) { txt.text = "Sự kiện"; EditorUtility.SetDirty(txt); }
            }

            // 4. Clear dangling references & ensure panel references are wired
            if (lobby.clanButton == null) lobby.clanButton = null;
            if (lobby.eventButton == null) lobby.eventButton = null;
            if (lobby.eventPanel == null) lobby.eventPanel = UnityEngine.Object.FindFirstObjectByType<EventPopupController>(FindObjectsInactive.Include);
            if (lobby.firstRechargePanel == null) lobby.firstRechargePanel = UnityEngine.Object.FindFirstObjectByType<FirstRechargePopupController>(FindObjectsInactive.Include);
            if (lobby.quickMenuPanel == null) lobby.quickMenuPanel = UnityEngine.Object.FindFirstObjectByType<QuickMenuPopupController>(FindObjectsInactive.Include);
            if (lobby.clanPanel == null) lobby.clanPanel = UnityEngine.Object.FindFirstObjectByType<ClanPanelController>(FindObjectsInactive.Include);
            if (lobby.friendsPanel == null) lobby.friendsPanel = UnityEngine.Object.FindFirstObjectByType<FriendsAndMarryController>(FindObjectsInactive.Include);
            if (lobby.mailPanel == null) lobby.mailPanel = UnityEngine.Object.FindFirstObjectByType<MailPanelController>(FindObjectsInactive.Include);
            if (lobby.slotMachinePanel == null) lobby.slotMachinePanel = UnityEngine.Object.FindFirstObjectByType<SlotMachinePanelController>(FindObjectsInactive.Include);

            // 5. Add the 5 secondary buttons into extraMenuDrawer (2-col clean grid)
            if (lobby.extraMenuDrawer != null)
            {
                var dRt = lobby.extraMenuDrawer.GetComponent<RectTransform>();
                if (dRt != null)
                {
                    dRt.anchorMin = new Vector2(0.5f, 0.5f);
                    dRt.anchorMax = new Vector2(0.5f, 0.5f);
                    dRt.pivot = new Vector2(0.5f, 0.5f);
                    dRt.sizeDelta = new Vector2(304f, 336f);
                    dRt.anchoredPosition = new Vector2(472f, -66f);
                    EditorUtility.SetDirty(dRt);
                }

                var dImg = lobby.extraMenuDrawer.GetComponent<Image>();
                if (dImg != null)
                    dImg.color = new Color(0.06f, 0.11f, 0.20f, 0.96f);

                // Disable any conflicting VerticalLayoutGroup / HorizontalLayoutGroup
                var vlg = lobby.extraMenuDrawer.GetComponent<VerticalLayoutGroup>();
                if (vlg != null) UnityEngine.Object.DestroyImmediate(vlg);
                var hlg = lobby.extraMenuDrawer.GetComponent<HorizontalLayoutGroup>();
                if (hlg != null) UnityEngine.Object.DestroyImmediate(hlg);

                var grid = lobby.extraMenuDrawer.GetComponent<GridLayoutGroup>();
                if (grid == null) grid = lobby.extraMenuDrawer.AddComponent<GridLayoutGroup>();
                grid.cellSize = new Vector2(134f, 54f);
                grid.spacing = new Vector2(10f, 8f);
                grid.padding = new RectOffset(13, 13, 14, 14);
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = 2;
                grid.childAlignment = TextAnchor.MiddleCenter;

                lobby.friendsButton = GetOrCreateDrawerButton(lobby.extraMenuDrawer.transform, "Drawer_FriendsBtn", "Bạn bè");
                lobby.drawerMailButton = GetOrCreateDrawerButton(lobby.extraMenuDrawer.transform, "Drawer_MailBtn", "Hộp thư");
                lobby.firstRechargeButton = GetOrCreateDrawerButton(lobby.extraMenuDrawer.transform, "Drawer_FirstRechargeBtn", "Nạp đầu");
                lobby.quickMenuButton = GetOrCreateDrawerButton(lobby.extraMenuDrawer.transform, "Drawer_QuickMenuBtn", "Trưởng thành");
                lobby.drawerSlotMachineButton = GetOrCreateDrawerButton(lobby.extraMenuDrawer.transform, "Drawer_SlotMachineBtn", "Slot Machine");

                lobby.extraMenuDrawer.SetActive(false);
                EditorUtility.SetDirty(lobby.extraMenuDrawer);
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[LOBBY_FIX_01] Applied! Removed {removedCount}/5 misplaced buttons, restored BottomChatBox (-335,-285)/(550,88), updated labels & extraMenuDrawer.");
        }

        private static Button GetOrCreateDrawerButton(Transform parent, string objName, string label)
        {
            var existing = parent.Find(objName);
            GameObject go = existing != null ? existing.gameObject : new GameObject(objName);
            if (existing == null) go.transform.SetParent(parent, false);

            var rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(132f, 38f);

            var img = go.GetComponent<Image>();
            if (img == null) img = go.AddComponent<Image>();
            img.color = new Color(0.14f, 0.28f, 0.48f, 0.95f);

            var btn = go.GetComponent<Button>();
            if (btn == null) btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            var lblTr = go.transform.Find("Text");
            GameObject lblGo = lblTr != null ? lblTr.gameObject : new GameObject("Text");
            if (lblTr == null) lblGo.transform.SetParent(go.transform, false);
            var lRt = lblGo.GetComponent<RectTransform>();
            if (lRt == null) lRt = lblGo.AddComponent<RectTransform>();
            lRt.anchorMin = Vector2.zero;
            lRt.anchorMax = Vector2.one;
            lRt.offsetMin = Vector2.zero;
            lRt.offsetMax = Vector2.zero;

            var txt = lblGo.GetComponent<Text>();
            if (txt == null) txt = lblGo.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.text = label;
            txt.fontSize = 15;
            txt.fontStyle = FontStyle.Bold;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            EditorUtility.SetDirty(go);
            return btn;
        }

        private static Transform FindByNameRecursive(string targetName)
        {
            foreach (var tr in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (tr.name == targetName) return tr;
            }
            return null;
        }
    }
}
#endif
