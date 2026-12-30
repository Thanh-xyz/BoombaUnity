using BoomBa.Core;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class SkinSymbolStonePanelController : MonoBehaviour
    {
        public enum Tab { Skin = 0, Symbol = 1, Stone = 2 }

        [Header("Tabs & Close")]
        public Button tabSkinButton;
        public Button tabSymbolButton;
        public Button tabStoneButton;
        public Button closeButton;

        [Header("4 Option Buttons")]
        public Button[] optionButtons;
        public Text[] optionLabels;
        public Text summaryText;

        [Header("Hero 1 Skin Spine Preview (Player1..4)")]
        public SkeletonDataAsset[] hero1SkinSkeletons;

        private LobbySceneController _lobby;
        private Tab _activeTab = Tab.Skin;
        private static readonly int[] FeaturedStoneIndices = { 2, 4, 7, 9 }; // Huyết thạch 3/5 & Phá thạch 3/5

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (tabSkinButton != null) tabSkinButton.onClick.AddListener(() => SwitchTab(Tab.Skin));
            if (tabSymbolButton != null) tabSymbolButton.onClick.AddListener(() => SwitchTab(Tab.Symbol));
            if (tabStoneButton != null) tabStoneButton.onClick.AddListener(() => SwitchTab(Tab.Stone));
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });

            if (optionButtons != null)
            {
                for (int i = 0; i < optionButtons.Length; i++)
                {
                    int idx = i;
                    if (optionButtons[idx] != null)
                        optionButtons[idx].onClick.AddListener(() => OnOptionClicked(idx));
                }
            }
        }

        public void SwitchTab(Tab tab)
        {
            _lobby?.PlayClick();
            _activeTab = tab;
            RefreshView();
        }

        public void RefreshView()
        {
            var skins = CosmeticBonusManager.GetAllSkins();
            var symbols = CosmeticBonusManager.GetAllSymbols();
            var stones = CosmeticBonusManager.GetAllStones();

            if (optionButtons != null)
            {
                for (int i = 0; i < optionButtons.Length; i++)
                {
                    if (optionButtons[i] == null) continue;
                    string label = "";
                    bool sel = false;

                    if (_activeTab == Tab.Skin && i < 4 && i < skins.Count)
                    {
                        var sk = skins[i];
                        sel = (CosmeticBonusManager.SelectedSkinId == sk.id);
                        label = $"{(sel ? "★ " : "")}{sk.name}\n(+{sk.hp} HP)";
                    }
                    else if (_activeTab == Tab.Symbol && i < symbols.Count)
                    {
                        var sy = symbols[i];
                        sel = (CosmeticBonusManager.SelectedSymbolId == sy.id);
                        label = $"{(sel ? "★ " : "")}[{sy.name}]\n({sy.effect})";
                    }
                    else if (_activeTab == Tab.Stone && i < FeaturedStoneIndices.Length && FeaturedStoneIndices[i] < stones.Count)
                    {
                        var st = stones[FeaturedStoneIndices[i]];
                        sel = (CosmeticBonusManager.GetEquippedStoneId(i % 3) == st.id);
                        label = $"{(sel ? "★ " : "")}{st.name}\n(HP+{st.hp} ATK+{st.atk})";
                    }

                    if (optionLabels != null && i < optionLabels.Length && optionLabels[i] != null)
                        optionLabels[i].text = label;
                    var img = optionButtons[i].GetComponent<Image>();
                    if (img != null) img.color = sel ? new Color(0.22f, 0.44f, 0.68f, 1f) : new Color(0.118f, 0.208f, 0.302f, 0.95f);
                }
            }

            if (summaryText != null)
            {
                string sym = CosmeticBonusManager.ActiveSymbolName;
                summaryText.text = $"Tổng cộng Thời trang/Danh hiệu/Đá: +{CosmeticBonusManager.GetTotalCosmeticHp()} HP  |  +{CosmeticBonusManager.GetTotalCosmeticAtk()} ATK" +
                    (!string.IsNullOrEmpty(sym) ? $"\nDanh hiệu đang đeo: [{sym}]" : "");
            }
        }

        public void OnOptionClicked(int idx)
        {
            _lobby?.PlayClick();
            int appliedSkinIdx = -1;
            if (_activeTab == Tab.Skin)
            {
                var skins = CosmeticBonusManager.GetAllSkins();
                if (idx < skins.Count)
                {
                    CosmeticBonusManager.SelectedSkinId = skins[idx].id;
                    appliedSkinIdx = idx;
                }
            }
            else if (_activeTab == Tab.Symbol)
            {
                var symbols = CosmeticBonusManager.GetAllSymbols();
                if (idx < symbols.Count)
                    CosmeticBonusManager.SelectedSymbolId = symbols[idx].id;
            }
            else if (_activeTab == Tab.Stone)
            {
                var stones = CosmeticBonusManager.GetAllStones();
                if (idx < FeaturedStoneIndices.Length && FeaturedStoneIndices[idx] < stones.Count)
                    CosmeticBonusManager.SetEquippedStoneId(idx % 3, stones[FeaturedStoneIndices[idx]].id);
            }

            _lobby?.RefreshAll();
            ApplyActiveHero1SkinPreview(appliedSkinIdx);
            RefreshView();
        }

        private void ApplyActiveHero1SkinPreview(int explicitIdx = -1)
        {
            if (GameSessionConfig.SelectedHeroId != 1 || _lobby == null || _lobby.heroPreviewSpine == null || hero1SkinSkeletons == null) return;
            int idx = explicitIdx;
            if (idx < 0)
            {
                var skins = CosmeticBonusManager.GetAllSkins();
                int selId = CosmeticBonusManager.SelectedSkinId;
                for (int i = 0; i < Mathf.Min(4, skins.Count); i++)
                    if (skins[i].id == selId) { idx = i; break; }
            }
            if (idx >= 0 && idx < hero1SkinSkeletons.Length && hero1SkinSkeletons[idx] != null)
            {
                _lobby.heroPreviewSpine.skeletonDataAsset = hero1SkinSkeletons[idx];
                _lobby.heroPreviewSpine.pmaVertexColors = false;
                _lobby.heroPreviewSpine.Initialize(true);
                _lobby.heroPreviewSpine.AnimationName = "Idle_Down";
            }
        }
    }
}
