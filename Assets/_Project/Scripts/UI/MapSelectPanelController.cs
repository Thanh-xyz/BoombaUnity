using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class MapSelectPanelController : MonoBehaviour
    {
        public static readonly (int mapId, string title)[] FeaturedMaps =
        {
            (1,    "Map 1 — Rừng Cỏ (Grass)"),
            (1011, "Map 1011 — Băng Giá (Ice)"),
            (1021, "Map 1021 — Sa Mạc (Desert)"),
            (1031, "Map 1031 — Xứ Kẹo (Candy)"),
            (1041, "Map 1041 — Núi Lửa (Volcano)"),
            (1051, "Map 1051 — Chiến Thuyền (Boat)"),
            (1061, "Map 1061 — Đại Dương (Sea)"),
            (2600, "Map 2600 — Đền Cổ (Angcovat)"),
            (2700, "Map 2700 — Sân Vàng 1 (Gold1)"),
            (3000, "Map 3000 — Kho Báu (Gold)")
        };

        [Header("Map Buttons (6 Themes)")]
        public Button[] mapButtons;
        public Text[] mapLabels;
        public Text[] mapStarTexts;

        [Header("Mode Toggle & Actions")]
        public Button modePvpButton;
        public Button modePveButton;
        public Button mode2v2Button;
        public Button modeZombieButton;
        public Button startBattleButton;
        public Button closeButton;

        private LobbySceneController _lobby;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (mapButtons != null)
            {
                for (int i = 0; i < mapButtons.Length && i < FeaturedMaps.Length; i++)
                {
                    int mId = FeaturedMaps[i].mapId;
                    if (mapButtons[i] != null)
                        mapButtons[i].onClick.AddListener(() => SelectMap(mId));
                }
            }

            if (modePvpButton != null) modePvpButton.onClick.AddListener(() => SelectMode(0));
            if (modePveButton != null) modePveButton.onClick.AddListener(() => SelectMode(1));
            if (mode2v2Button != null) mode2v2Button.onClick.AddListener(() => SelectMode(2));
            if (modeZombieButton != null) modeZombieButton.onClick.AddListener(() => SelectMode(3));
            if (startBattleButton != null) startBattleButton.onClick.AddListener(() => { GameSessionConfig.SelectedCampaignStageId = 0; _lobby?.EnterBattle(); });
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
        }

        public void SelectMap(int mapId)
        {
            _lobby?.PlayClick();
            GameSessionConfig.SelectedMapId = mapId;
            GameSessionConfig.UserManuallyPickedMap = true;
            _lobby?.RefreshAll();
            RefreshView();
        }

        public void SelectMode(int mode)
        {
            _lobby?.PlayClick();
            GameSessionConfig.SelectedMode = mode;
            _lobby?.RefreshAll();
            RefreshView();
        }

        public void RefreshView()
        {
            int curMap = GameSessionConfig.SelectedMapId;
            int curMode = GameSessionConfig.SelectedMode;

            if (mapButtons != null)
            {
                for (int i = 0; i < mapButtons.Length && i < FeaturedMaps.Length; i++)
                {
                    var (mId, title) = FeaturedMaps[i];
                    bool sel = (curMap == mId);
                    int best = GameSessionConfig.GetMapBestStars(mId);

                    if (mapLabels != null && i < mapLabels.Length && mapLabels[i] != null)
                        mapLabels[i].text = title;

                    if (mapStarTexts != null && i < mapStarTexts.Length && mapStarTexts[i] != null)
                        mapStarTexts[i].text = new string('★', best) + new string('☆', 3 - best);

                    var img = mapButtons[i] != null ? mapButtons[i].GetComponent<Image>() : null;
                    if (img != null)
                        img.color = sel ? new Color(1f, 0.9f, 0.4f, 1f) : Color.white;
                }
            }

            if (modePvpButton != null && modePvpButton.image != null)
                modePvpButton.image.color = (curMode == 0) ? new Color(0.55f, 1f, 0.6f, 1f) : Color.white;
            if (modePveButton != null && modePveButton.image != null)
                modePveButton.image.color = (curMode == 1) ? new Color(1f, 0.65f, 0.45f, 1f) : Color.white;
            if (mode2v2Button != null && mode2v2Button.image != null)
                mode2v2Button.image.color = (curMode == 2) ? new Color(0.45f, 0.85f, 1f, 1f) : Color.white;
            if (modeZombieButton != null && modeZombieButton.image != null)
                modeZombieButton.image.color = (curMode == 3) ? new Color(0.4f, 1f, 0.4f, 1f) : Color.white;
        }
    }
}
