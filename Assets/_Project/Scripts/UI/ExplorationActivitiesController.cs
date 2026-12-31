using System;
using System.IO;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class ExplorationActivitiesController : MonoBehaviour
    {
        [Serializable]
        private class ActivityTipData
        {
            public int id;
            public string name;
            public string desc;
        }

        [Serializable]
        private class ActivityTipList
        {
            public ActivityTipData[] tip_action;
        }

        private static ActivityTipList _activityTips;
        private static bool _activityTipsLoaded;

        public static string GetActivityTip(int tipId)
        {
            if (!_activityTipsLoaded)
            {
                _activityTipsLoaded = true;
                try
                {
                    string path = BoomBaAssetPaths.ResolveAssetPath("Database", "tip_action.txt");
                    if (File.Exists(path))
                        _activityTips = JsonUtility.FromJson<ActivityTipList>(File.ReadAllText(path));
                }
                catch (Exception exception)
                {
                    Debug.LogWarning($"Could not load activity tips: {exception.Message}");
                }
            }

            if (_activityTips?.tip_action == null) return string.Empty;
            for (int i = 0; i < _activityTips.tip_action.Length; i++)
            {
                ActivityTipData tip = _activityTips.tip_action[i];
                if (tip != null && tip.id == tipId) return tip.desc ?? string.Empty;
            }
            return string.Empty;
        }

        public LobbySceneController lobby;

        [Header("Activity Hub")]
        public GameObject activityHubRoot;
        public Button hubCloseBtn;
        public Button hubBackdropBtn;
        public Button hubHuntingBtn;
        public Button hubMaterialBtn;
        public Button hubWorldBossBtn;
        public Button hubElementTableBtn;

        [Header("1. PopupHunting (835x556)")]
        public GameObject popupHunting;
        public Button huntingCloseBtn;
        public Button huntingBackdropBtn;
        public Text huntingAttemptsTxt;
        public Button huntingAddAttemptBtn;
        public RectTransform huntingGateListContent;
        public Text huntingStatusTxt;

        [Header("2. PopupMaterialAction (898x577)")]
        public GameObject popupMaterialAction;
        public Button materialCloseBtn;
        public Button materialBackdropBtn;
        public Text materialAttemptsTxt;
        public Button materialAddAttemptBtn;
        public RectTransform materialGateListContent;
        public Text materialStatusTxt;

        [Header("3. PopupSysTable (539x339)")]
        public GameObject popupSysTable;
        public Button sysTableCloseBtn;
        public Button sysTableBackdropBtn;

        [Header("Shared Sprites")]
        public Sprite bgrItemLabelSprite;
        public Sprite itemGoldSprite;
        public Sprite roundBorder1Sprite;
        public Sprite maskRoundSprite;
        public Sprite btnType12Sprite;
        public Sprite iconToxicSprite;
        public Sprite[] materialIcons; // 25 material_*.png

        private static string HuntKey => $"BoomBa_HuntAttempts_{System.DateTime.Now:yyyyMMdd}";
        private static string MatKey => $"BoomBa_MatAttempts_{System.DateTime.Now:yyyyMMdd}";

        public static int GetRequiredLevelForActivityFloor(int activityType, int floorLevel)
        {
            int clamped = Mathf.Clamp(floorLevel, 1, 5);
            return clamped switch
            {
                1 => 1,
                2 => 10,
                3 => 20,
                4 => 30,
                _ => 40
            };
        }

        public static int GetRemainingActivityAttempts(int activityType)
        {
            string key = activityType == 1 ? HuntKey : activityType == 2 ? MatKey : null;
            if (key == null) return 0;
            return Mathf.Max(0, PlayerPrefs.GetInt(key, 3));
        }

        public static bool CanEnterActivityFloor(int activityType, int floorLevel, int userLevel, out string reason)
        {
            int reqLv = GetRequiredLevelForActivityFloor(activityType, floorLevel);
            if (userLevel < reqLv)
            {
                reason = $"Cần đạt Lv.{reqLv} để mở tầng {Mathf.Clamp(floorLevel, 1, 5)}!";
                return false;
            }
            if (GetRemainingActivityAttempts(activityType) <= 0)
            {
                reason = activityType == 1
                    ? "Hết lượt Đi Săn! Bấm dấu (+) để mua thêm lượt."
                    : "Hết lượt Đảo Tinh Thạch! Bấm (+) để mua thêm.";
                return false;
            }
            reason = string.Empty;
            return true;
        }

        public static bool TryConsumeActivityAttempt(int activityType)
        {
            string key = activityType == 1 ? HuntKey : activityType == 2 ? MatKey : null;
            if (key == null) return false;
            int remaining = PlayerPrefs.GetInt(key, 3);
            if (remaining <= 0) return false;
            PlayerPrefs.SetInt(key, remaining - 1);
            PlayerPrefs.Save();
            return true;
        }

        private int HuntingAttempts
        {
            get => PlayerPrefs.GetInt(HuntKey, 3);
            set { PlayerPrefs.SetInt(HuntKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        private int MaterialAttempts
        {
            get => PlayerPrefs.GetInt(MatKey, 3);
            set { PlayerPrefs.SetInt(MatKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        private void Awake()
        {
            if (lobby == null) lobby = FindFirstObjectByType<LobbySceneController>();
            WireButtons();
        }

        private void WireButtons()
        {
            if (hubCloseBtn != null) hubCloseBtn.onClick.AddListener(CloseAll);
            if (hubBackdropBtn != null) hubBackdropBtn.onClick.AddListener(CloseAll);
            if (hubHuntingBtn != null) hubHuntingBtn.onClick.AddListener(OpenHunting);
            if (hubMaterialBtn != null) hubMaterialBtn.onClick.AddListener(OpenMaterialAction);
            if (hubWorldBossBtn != null) hubWorldBossBtn.onClick.AddListener(() => { CloseAll(); lobby?.OpenWorldBossPanel(); });
            if (hubElementTableBtn != null) hubElementTableBtn.onClick.AddListener(OpenSysTable);

            if (huntingCloseBtn != null) huntingCloseBtn.onClick.AddListener(CloseAll);
            if (huntingBackdropBtn != null) huntingBackdropBtn.onClick.AddListener(CloseAll);
            if (huntingAddAttemptBtn != null) huntingAddAttemptBtn.onClick.AddListener(() =>
            {
                if (PlayerEconomy.TrySpendGem(20)) { HuntingAttempts++; RefreshHuntingView(); }
            });

            if (materialCloseBtn != null) materialCloseBtn.onClick.AddListener(CloseAll);
            if (materialBackdropBtn != null) materialBackdropBtn.onClick.AddListener(CloseAll);
            if (materialAddAttemptBtn != null) materialAddAttemptBtn.onClick.AddListener(() =>
            {
                if (PlayerEconomy.TrySpendGem(20)) { MaterialAttempts++; RefreshMaterialView(); }
            });

            if (sysTableCloseBtn != null) sysTableCloseBtn.onClick.AddListener(CloseAll);
            if (sysTableBackdropBtn != null) sysTableBackdropBtn.onClick.AddListener(CloseAll);
        }

        public void CloseAll()
        {
            lobby?.PlayClick();
            if (activityHubRoot != null) activityHubRoot.SetActive(false);
            if (popupHunting != null) popupHunting.SetActive(false);
            if (popupMaterialAction != null) popupMaterialAction.SetActive(false);
            if (popupSysTable != null) popupSysTable.SetActive(false);
        }

        public void OpenActivityHub()
        {
            CloseAll();
            if (activityHubRoot != null) { activityHubRoot.SetActive(true); activityHubRoot.transform.SetAsLastSibling(); }
        }

        public void OpenHunting()
        {
            CloseAll();
            if (popupHunting == null) return;
            popupHunting.SetActive(true);
            popupHunting.transform.SetAsLastSibling();
            RefreshHuntingView();
        }

        public void OpenMaterialAction()
        {
            CloseAll();
            if (popupMaterialAction == null) return;
            popupMaterialAction.SetActive(true);
            popupMaterialAction.transform.SetAsLastSibling();
            RefreshMaterialView();
        }

        public void OpenSysTable()
        {
            CloseAll();
            if (popupSysTable == null) return;
            popupSysTable.SetActive(true);
            popupSysTable.transform.SetAsLastSibling();
        }

        private void RefreshHuntingView()
        {
            if (huntingAttemptsTxt != null) huntingAttemptsTxt.text = $"Lượt còn lại: {HuntingAttempts}/3";
            if (huntingGateListContent == null) return;
            for (int i = huntingGateListContent.childCount - 1; i >= 0; i--)
                Destroy(huntingGateListContent.GetChild(i).gameObject);

            string[] rewardLabels = { "80K", "120K", "180K", "260K", "400K" };

            for (int i = 0; i < 5; i++)
            {
                int lv = i + 1;

                var row = new GameObject($"ItemGateHunting_{lv}");
                row.transform.SetParent(huntingGateListContent, false);
                var bg = row.AddComponent<Image>();
                bg.sprite = bgrItemLabelSprite;
                bg.type = Image.Type.Sliced;

                CreateTxt("Lbl", row.transform, "ĐI SĂN", new Vector2(-280f, 0f), new Vector2(130f, 40f), 22, Color.white, TextAnchor.MiddleLeft, true);
                CreateTxt("Level", row.transform, lv.ToString(), new Vector2(-180f, 2f), new Vector2(60f, 48f), 35, new Color(1f, 0.86f, 0.25f, 1f), TextAnchor.MiddleCenter, true);

                var rewBox = CreateImg("Reward", row.transform, itemGoldSprite, new Vector2(-35f, 0f), new Vector2(82f, 82f), Color.white, true);
                CreateImg("Border", rewBox.transform, roundBorder1Sprite, Vector2.zero, new Vector2(96f, 96f), Color.white, true);
                CreateTxt("Amt", row.transform, rewardLabels[i], new Vector2(56f, 0f), new Vector2(90f, 34f), 22, Color.white, TextAnchor.MiddleLeft, true);

                int reqLv = GetRequiredLevelForActivityFloor(1, lv);
                bool unlocked = PlayerEconomy.UserLevel >= reqLv;
                string btnLabel = unlocked ? "Tham gia" : $"Cần Lv.{reqLv}";
                var joinBtn = CreateBtn("Button_Revice", row.transform, btnType12Sprite, btnLabel, new Vector2(252f, 0f), new Vector2(190f, 60f), 20, unlocked ? Color.white : new Color(0.85f, 0.78f, 0.72f, 1f), true);
                joinBtn.onClick.AddListener(() => StartHuntingActivity(lv));
            }
        }

        public bool StartHuntingActivity(int lv)
        {
            lobby?.PlayClick();
            if (!CanEnterActivityFloor(1, lv, PlayerEconomy.UserLevel, out string reason))
            {
                if (huntingStatusTxt != null) huntingStatusTxt.text = reason;
                return false;
            }
            if (!TryConsumeActivityAttempt(1))
            {
                if (huntingStatusTxt != null) huntingStatusTxt.text = "Hết lượt Đi Săn! Bấm dấu (+) để mua thêm lượt.";
                return false;
            }
            GameSessionConfig.SelectedActivityType = 1;
            GameSessionConfig.SelectedActivityLevel = Mathf.Clamp(lv, 1, 5);
            GameSessionConfig.SelectedCampaignStageId = 0;
            GameSessionConfig.SelectedMode = 1;
            GameSessionConfig.SelectedMapId = 2700 + (GameSessionConfig.SelectedActivityLevel - 1);
            lobby?.EnterBattle();
            return true;
        }

        private void RefreshMaterialView()
        {
            if (materialAttemptsTxt != null) materialAttemptsTxt.text = $"Lượt còn lại: {MaterialAttempts}/3";
            if (materialGateListContent == null) return;
            for (int i = materialGateListContent.childCount - 1; i >= 0; i--)
                Destroy(materialGateListContent.GetChild(i).gameObject);

            string[] toxicLabels = { "Độc 10%", "Độc 20%", "Độc 35%", "Độc 50%", "Độc 70%" };
            int[] matIndices = { 0, 4, 9, 14, 19 };

            for (int i = 0; i < 5; i++)
            {
                int lv = i + 1;
                var row = new GameObject($"ItemGateMaterial_{lv}");
                row.transform.SetParent(materialGateListContent, false);
                var bg = row.AddComponent<Image>();
                bg.sprite = bgrItemLabelSprite;
                bg.type = Image.Type.Sliced;

                CreateTxt("Lbl", row.transform, "Tinh thạch:", new Vector2(-325f, 0f), new Vector2(130f, 36f), 20, Color.white, TextAnchor.MiddleLeft, true);
                CreateTxt("Level", row.transform, lv.ToString(), new Vector2(-235f, 2f), new Vector2(56f, 48f), 35, new Color(1f, 0.86f, 0.25f, 1f), TextAnchor.MiddleCenter, true);

                // ItemRankMaterial (100x100: mask_round + material_*.png + round_border1)
                Sprite matSp = (materialIcons != null && materialIcons.Length > 0)
                    ? materialIcons[matIndices[i] % materialIcons.Length] : itemGoldSprite;
                var matRoot = CreateImg("ItemRankMaterial", row.transform, maskRoundSprite, new Vector2(-135f, 0f), new Vector2(94f, 94f), Color.white, true);
                CreateImg("MatIco", matRoot.transform, matSp, Vector2.zero, new Vector2(74f, 74f), Color.white, true);
                CreateImg("Border", matRoot.transform, roundBorder1Sprite, Vector2.zero, new Vector2(96f, 96f), Color.white, true);

                // Toxic (icon_toxic + #7CEA3E text + InfoToxic button)
                var toxBtn = CreateBtn("InfoToxic", row.transform, iconToxicSprite, "", new Vector2(12f, 0f), new Vector2(58f, 46f), 14, Color.white, false);
                string toxLbl = toxicLabels[i];
                CreateTxt("Text_toxic", row.transform, toxLbl, new Vector2(102f, 0f), new Vector2(115f, 34f), 20, new Color(0.486f, 0.918f, 0.243f, 1f), TextAnchor.MiddleLeft, true);
                toxBtn.onClick.AddListener(() =>
                {
                    lobby?.PlayClick();
                    if (lobby?.equipPanel != null)
                        lobby.equipPanel.OnSkillInfoRequested?.Invoke("Tinh Thạch", GetActivityTip(3), iconToxicSprite);
                });

                int reqLv = GetRequiredLevelForActivityFloor(2, lv);
                bool unlocked = PlayerEconomy.UserLevel >= reqLv;
                string btnLabel = unlocked ? "Tham gia" : $"Cần Lv.{reqLv}";
                var joinBtn = CreateBtn("Button_Revice", row.transform, btnType12Sprite, btnLabel, new Vector2(288f, 0f), new Vector2(190f, 60f), 20, unlocked ? Color.white : new Color(0.85f, 0.78f, 0.72f, 1f), true);
                joinBtn.onClick.AddListener(() => StartMaterialActivity(lv));
            }
        }

        public bool StartMaterialActivity(int lv)
        {
            lobby?.PlayClick();
            if (!CanEnterActivityFloor(2, lv, PlayerEconomy.UserLevel, out string reason))
            {
                if (materialStatusTxt != null) materialStatusTxt.text = reason;
                return false;
            }
            if (!TryConsumeActivityAttempt(2))
            {
                if (materialStatusTxt != null) materialStatusTxt.text = "Hết lượt Đảo Tinh Thạch! Bấm (+) để mua thêm.";
                return false;
            }
            GameSessionConfig.SelectedActivityType = 2;
            GameSessionConfig.SelectedActivityLevel = Mathf.Clamp(lv, 1, 5);
            GameSessionConfig.SelectedCampaignStageId = 0;
            GameSessionConfig.SelectedMode = 1;
            GameSessionConfig.SelectedMapId = 1000 + GameSessionConfig.SelectedActivityLevel * 10;
            lobby?.EnterBattle();
            return true;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col, bool aspect)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>(); im.sprite = sp; im.color = col; im.preserveAspect = aspect; im.raycastTarget = false;
            return im;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fs, Color col, TextAnchor align, bool outline)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>(); t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fs; t.fontStyle = FontStyle.Bold; t.alignment = align; t.color = col; t.raycastTarget = false;
            if (outline) { var o = go.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(1.4f, -1.4f); }
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fs, Color col, bool outline)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>(); im.sprite = sp;
            im.type = (sp != null && sp.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            im.preserveAspect = (sp != null && sp.border == Vector4.zero);
            var btn = go.AddComponent<Button>(); btn.targetGraphic = im;
            if (!string.IsNullOrEmpty(label)) CreateTxt("Lbl", go.transform, label, Vector2.zero, size - new Vector2(8f, 4f), fs, col, TextAnchor.MiddleCenter, outline);
            return btn;
        }
    }
}
