using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class QuickMenuPopupController : MonoBehaviour
    {
        [Header("QuickMenu UI")]
        public Button closeButton;
        public Transform categoryListContent;
        public Transform functionListContent;

        [Header("Sprites")]
        public Sprite catBtnSprite;
        public Sprite itemBgSprite;
        public Sprite goBtnSprite;

        private LobbySceneController _lobby;
        private Font _font;
        private int _selectedCatIndex;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (closeButton != null)
                closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
        }

        public void SelectCategory(int index)
        {
            _selectedCatIndex = index;
            RefreshView();
        }

        public void RefreshView()
        {
            var cats = EventAndQuickMenuManager.GetCategories();
            if (cats.Count == 0) return;
            _selectedCatIndex = Mathf.Clamp(_selectedCatIndex, 0, cats.Count - 1);

            if (categoryListContent != null)
            {
                for (int i = categoryListContent.childCount - 1; i >= 0; i--)
                    Destroy(categoryListContent.GetChild(i).gameObject);

                for (int i = 0; i < cats.Count; i++)
                {
                    var cat = cats[i];
                    bool sel = (i == _selectedCatIndex);
                    var g = new GameObject($"Cat_{cat.id}");
                    g.transform.SetParent(categoryListContent, false);
                    var rt = g.AddComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(198f, 40f);
                    var le = g.AddComponent<LayoutElement>();
                    le.preferredWidth = 198f; le.preferredHeight = 40f;
                    var img = g.AddComponent<Image>();
                    img.sprite = catBtnSprite;
                    img.type = catBtnSprite != null ? Image.Type.Sliced : Image.Type.Simple;
                    img.color = sel ? new Color(0.22f, 0.72f, 0.35f, 1f) : new Color(0.76f, 0.82f, 0.9f, 1f);
                    var btn = g.AddComponent<Button>();
                    btn.targetGraphic = img;
                    int capIdx = i;
                    btn.onClick.AddListener(() => { _lobby?.PlayClick(); SelectCategory(capIdx); });
                    var txt = CreateText("Lbl", g.transform, cat.name, Vector2.zero, new Vector2(184f, 34f), 16, Color.white, TextAnchor.MiddleCenter);
                    var ol = txt.GetComponent<Outline>();
                    if (ol != null) ol.effectDistance = new Vector2(1.4f, -1.4f);
                }
            }

            if (functionListContent != null)
            {
                for (int i = functionListContent.childCount - 1; i >= 0; i--)
                    Destroy(functionListContent.GetChild(i).gameObject);

                var curCat = cats[_selectedCatIndex];
                if (curCat.functions != null)
                {
                    for (int i = 0; i < curCat.functions.Length; i++)
                    {
                        var f = EventAndQuickMenuManager.GetFunctionById(curCat.functions[i]);
                        if (f == null) continue;

                        var row = new GameObject($"Func_{f.id}");
                        row.transform.SetParent(functionListContent, false);
                        var rt = row.AddComponent<RectTransform>();
                        rt.sizeDelta = new Vector2(740f, 78f);
                        var le = row.AddComponent<LayoutElement>();
                        le.preferredWidth = 740f; le.preferredHeight = 78f;
                        var bg = row.AddComponent<Image>();
                        bg.sprite = itemBgSprite;
                        bg.type = itemBgSprite != null ? Image.Type.Sliced : Image.Type.Simple;

                        CreateText("Name", row.transform, f.name, new Vector2(-105f, 16f), new Vector2(480f, 28f), 18, new Color(1f, 0.88f, 0.32f, 1f), TextAnchor.MiddleLeft);
                        CreateText("Desc", row.transform, f.desc, new Vector2(-105f, -15f), new Vector2(480f, 26f), 14, Color.white, TextAnchor.MiddleLeft);

                        var bGo = new GameObject("BtnGo");
                        bGo.transform.SetParent(row.transform, false);
                        var bRt = bGo.AddComponent<RectTransform>();
                        bRt.anchoredPosition = new Vector2(280f, 0f);
                        bRt.sizeDelta = new Vector2(130f, 46f);
                        var bImg = bGo.AddComponent<Image>();
                        bImg.sprite = goBtnSprite;
                        bImg.type = goBtnSprite != null ? Image.Type.Sliced : Image.Type.Simple;
                        var btn = bGo.AddComponent<Button>();
                        btn.targetGraphic = bImg;
                        int capFuncId = f.id;
                        btn.onClick.AddListener(() => NavigateToFunction(capFuncId));
                        CreateText("GoTxt", bGo.transform, "Đi tới", Vector2.zero, new Vector2(120f, 36f), 16, Color.white, TextAnchor.MiddleCenter);
                    }
                }
            }
        }

        public void NavigateToFunction(int funcId)
        {
            _lobby?.PlayClick();
            if (_lobby == null) return;
            switch (funcId)
            {
                case 1: // Đổi quà / Sự kiện
                    _lobby.OpenEventPanel();
                    break;
                case 2: // Săn vàng
                    OpenActivityHub(1);
                    break;
                case 3: // Nạp đầu / Cửa hàng
                    if (_lobby.firstRechargePanel != null) _lobby.OpenFirstRechargePanel();
                    else _lobby.OpenShopPanel();
                    break;
                case 4: // Chiến dịch / Phó bản Boss
                    _lobby.OpenCampaignPanel();
                    break;
                case 5: // Đảo Tinh Thạch
                    OpenActivityHub(2);
                    break;
                case 6: // Rèn Bom
                    _lobby.OpenUpgradePanel();
                    break;
                case 7: // Rương may mắn
                    _lobby.OpenLuckyBoxPanel();
                    break;
                case 8: // Vòng quay
                    _lobby.OpenLuckySpinPanel();
                    break;
                case 9: // Thời trang
                    _lobby.OpenEquipPanel();
                    if (_lobby.equipPanel != null)
                        _lobby.equipPanel.SwitchTab(EquipPanelController.EquipTab.Skin);
                    break;
                case 10: // Thú cưng
                    _lobby.OpenEquipPanel();
                    if (_lobby.equipPanel != null)
                        _lobby.equipPanel.SwitchTab(EquipPanelController.EquipTab.Pet);
                    break;
                case 11: // Cho Pet ăn
                    _lobby.OpenPetFoodPanel();
                    break;
                case 12: // Cửa hàng
                    _lobby.OpenShopPanel();
                    break;
                case 13: // Sự kiện
                    _lobby.OpenEventPanel();
                    break;
                case 14: // Phụ kiện / Rèn Thiết bị
                    _lobby.OpenGadgetPanel();
                    break;
                case 15: // Đấu trường / Phòng đấu
                    if (_lobby.roomTeamPanel != null) _lobby.OpenRoomTeamPanel(false);
                    else _lobby.OpenRankTopPanel();
                    break;
                case 16: // Vượt ải 100 màn
                    _lobby.OpenLevelModePanel();
                    break;
                default:
                    _lobby.CloseAllSubPanels();
                    break;
            }
        }

        private void OpenActivityHub(int activityType)
        {
            var activities = FindFirstObjectByType<ExplorationActivitiesController>(FindObjectsInactive.Include);
            if (activities == null)
            {
                _lobby.OpenCampaignPanel();
                return;
            }

            _lobby.CloseAllSubPanels();
            if (activityType == 1 && activities.popupHunting != null)
            {
                activities.OpenHunting();
                return;
            }
            if (activityType == 2 && activities.popupMaterialAction != null)
            {
                activities.OpenMaterialAction();
                return;
            }
            activities.OpenActivityHub();
        }

        private Text CreateText(string name, Transform parent, string txt, Vector2 pos, Vector2 size, int fontSize, Color col, TextAnchor align)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = g.AddComponent<Text>();
            t.font = _font; t.text = txt; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold;
            t.color = col; t.alignment = align; t.raycastTarget = false;
            var ol = g.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.85f);
            ol.effectDistance = new Vector2(1.1f, -1.1f);
            return t;
        }
    }
}
