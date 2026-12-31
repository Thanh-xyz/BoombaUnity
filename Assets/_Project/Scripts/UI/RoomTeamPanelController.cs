using BoomBa.Core;
using BoomBa.Data;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class RoomTeamPanelController : MonoBehaviour
    {
        [Header("Header & Core")]
        public Text roomTitleText;
        public Button backButton;
        public FullEquipRosterCatalog rosterCatalog;
        public Material spineUiMaterial;
        public SearchArenaOverlay searchOverlay;

        [Header("Slot 1 (Player)")]
        public SkeletonGraphic playerHeroSpine;
        public SkeletonGraphic playerPetSpine;
        public SkeletonGraphic playerBombSpine;
        public Text playerNameText;
        public Image playerRankSmallIcon;
        public Text playerLevelText;

        [Header("Slot 2 (Teammate 2v2 Toggle)")]
        public Button teammateSlotButton;
        public GameObject inviteGroup;
        public GameObject teammateActiveGroup;
        public SkeletonGraphic teammateHeroSpine;
        public Text teammateNameText;
        public Text teammateLevelText;

        [Header("PanelRightTeam (Rank & Stats)")]
        public Image rankTitleBanner;
        public Text rankNameText;
        public Button iconRankButton;
        public Image iconRankImage;
        public Text trophyText;
        public Text winRateText;
        public Text winStreakText;
        public Text winsText;
        public Text lossesText;

        [Header("Mode & Map Quick Select")]
        public Button mode1v1Button;
        public Button mode2v2Button;
        public Button modeZombieButton;
        public Button mapPrevButton;
        public Button mapNextButton;
        public Text mapNameText;

        [Header("Actions & Bottom Bar")]
        public Button openArenaButton;
        public Button openGiftRankButton;
        public Button startButton;
        public Button chatButton;
        public Text chatToastText;
        public Button equipItemsButton;
        public GameObject notifyTrainRoot;

        [Header("Rank Sprites")]
        public Sprite[] rankLargeSprites;  // 34
        public Sprite[] rankSmallSprites;  // 34
        public Sprite[] rankTierBanners;   // 7

        private LobbySceneController _lobby;
        private int _chatMsgIdx;
        private static readonly string[] QuickChats =
        {
            "Chào mọi người! Chiến thôi!",
            "Chuẩn bị đặt bom nào!",
            "Cùng gánh team 2v2 nhé!",
            "Hôm nay nhất định lên hạng!"
        };

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (backButton != null)
                backButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (teammateSlotButton != null)
                teammateSlotButton.onClick.AddListener(ToggleTeammate2v2);
            if (iconRankButton != null)
                iconRankButton.onClick.AddListener(() => _lobby?.giftRankController?.OpenGiftRank());
            if (openGiftRankButton != null)
                openGiftRankButton.onClick.AddListener(() => _lobby?.giftRankController?.OpenGiftRank());
            if (openArenaButton != null)
                openArenaButton.onClick.AddListener(() => _lobby?.OpenArenaPanel());

            if (mode1v1Button != null) mode1v1Button.onClick.AddListener(() => SetMode(0));
            if (mode2v2Button != null) mode2v2Button.onClick.AddListener(() => SetMode(2));
            if (modeZombieButton != null) modeZombieButton.onClick.AddListener(() => SetMode(3));

            if (mapPrevButton != null) mapPrevButton.onClick.AddListener(() => CycleMap(-1));
            if (mapNextButton != null) mapNextButton.onClick.AddListener(() => CycleMap(1));

            if (startButton != null) startButton.onClick.AddListener(OnClickStart);
            if (chatButton != null) chatButton.onClick.AddListener(OnClickQuickChat);
            if (equipItemsButton != null) equipItemsButton.onClick.AddListener(OnClickEquipItems);
        }

        public void OpenRoom(bool isPractice)
        {
            GameSessionConfig.IsPracticeMode = isPractice;
            GameSessionConfig.IsArenaMatch = false;
            GameSessionConfig.UserManuallyPickedMap = false;
            if (GameSessionConfig.SelectedMode == 1) GameSessionConfig.SelectedMode = 0;
            gameObject.SetActive(true);
            RefreshView();
        }

        public void ToggleTeammate2v2()
        {
            _lobby?.PlayClick();
            GameSessionConfig.SelectedMode = (GameSessionConfig.SelectedMode == 2) ? 0 : 2;
            RefreshView();
        }

        private void SetMode(int mode)
        {
            _lobby?.PlayClick();
            GameSessionConfig.SelectedMode = mode;
            RefreshView();
        }

        private static readonly int[] CuratedMapIds = { 2000, 2100, 2200, 2300, 2400, 2500, 1061, 2600, 2700, 3000 };

        private void CycleMap(int delta)
        {
            _lobby?.PlayClick();
            int idx = 0;
            for (int i = 0; i < CuratedMapIds.Length; i++)
                if (CuratedMapIds[i] == GameSessionConfig.SelectedMapId) { idx = i; break; }
            idx = (idx + delta + CuratedMapIds.Length) % CuratedMapIds.Length;
            GameSessionConfig.SelectedMapId = CuratedMapIds[idx];
            GameSessionConfig.UserManuallyPickedMap = true;
            RefreshView();
        }

        public void SelectRandomMapInTheme()
        {
            _lobby?.PlayClick();
            var curEntry = MapArchiveCatalog.GetEntryById(GameSessionConfig.SelectedMapId);
            string theme = curEntry != null ? curEntry.theme : "grass";
            GameSessionConfig.SelectedMapId = MapArchiveCatalog.GetRandomMapInTheme(theme);
            GameSessionConfig.UserManuallyPickedMap = true;
            RefreshView();
        }

        private void OnClickStart()
        {
            _lobby?.PlayClick();
            if (searchOverlay != null)
                searchOverlay.StartSearch(_lobby, false, 1.8f);
            else
            {
                GameSessionConfig.SelectedCampaignStageId = 0;
                GameSessionConfig.SelectedActivityType = 0;
                GameSessionConfig.SelectedWarClanGateId = 0;
                GameSessionConfig.IsSuperBossMode = false;
                if (!GameSessionConfig.UserManuallyPickedMap)
                    GameSessionConfig.SelectedMapId = SearchArenaOverlay.PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
                GameSessionConfig.UserManuallyPickedMap = true;
                _lobby?.EnterBattle();
            }
        }

        private void OnClickQuickChat()
        {
            _lobby?.PlayClick();
            if (chatToastText != null)
            {
                chatToastText.text = QuickChats[_chatMsgIdx % QuickChats.Length];
                _chatMsgIdx++;
            }
        }

        public void OnClickEquipItems()
        {
            _lobby?.PlayClick();
            var ufoCtrl = FindFirstObjectByType<UfoAndChooseEquipController>(FindObjectsInactive.Include);
            if (ufoCtrl != null)
                ufoCtrl.OpenChooseEquip();
        }

        public void RefreshView()
        {
            bool practice = GameSessionConfig.IsPracticeMode;
            if (roomTitleText != null)
                roomTitleText.text = practice ? "PHÒNG LUYỆN TẬP" : "PHÒNG ĐẤU XẾP HẠNG";
            if (notifyTrainRoot != null)
                notifyTrainRoot.SetActive(practice);

            // Player slot
            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
            if (playerNameText != null) playerNameText.text = pName;
            if (playerLevelText != null) playerLevelText.text = $"Lv.{PlayerEconomy.UserLevel}";

            var curRank = RankSystem.GetCurrentRank();
            int rankIdx = Mathf.Clamp(curRank.id - 1, 0, 33);
            int tierIdx = Mathf.Clamp(RankSystem.GetRankTierIndex(curRank.id) - 1, 0, 6);

            if (playerRankSmallIcon != null && rankSmallSprites != null && rankIdx < rankSmallSprites.Length)
            {
                playerRankSmallIcon.sprite = rankSmallSprites[rankIdx];
                playerRankSmallIcon.preserveAspect = true;
            }
            if (iconRankImage != null && rankLargeSprites != null && rankIdx < rankLargeSprites.Length)
            {
                iconRankImage.sprite = rankLargeSprites[rankIdx];
                iconRankImage.preserveAspect = true;
            }
            if (rankTitleBanner != null && rankTierBanners != null && tierIdx < rankTierBanners.Length)
            {
                rankTitleBanner.sprite = rankTierBanners[tierIdx];
                rankTitleBanner.preserveAspect = true;
            }
            if (rankNameText != null) rankNameText.text = curRank.name;

            if (trophyText != null) trophyText.text = RankSystem.Trophy.ToString("N0");
            if (winRateText != null) winRateText.text = $"{RankSystem.WinRatePercent:0.#}%";
            if (winStreakText != null) winStreakText.text = RankSystem.WinStreak.ToString();
            if (winsText != null) winsText.text = RankSystem.PvpWins.ToString();
            if (lossesText != null) lossesText.text = RankSystem.PvpLosses.ToString();

            // Teammate 2v2 toggle
            bool is2v2 = GameSessionConfig.SelectedMode == 2;
            if (inviteGroup != null) inviteGroup.SetActive(!is2v2);
            if (teammateActiveGroup != null) teammateActiveGroup.SetActive(is2v2);
            if (teammateNameText != null) teammateNameText.text = "Đồng Đội AI";
            if (teammateLevelText != null) teammateLevelText.text = $"Lv.{Mathf.Max(1, PlayerEconomy.UserLevel)}";

            // Mode button highlight
            HighlightBtn(mode1v1Button, GameSessionConfig.SelectedMode == 0);
            HighlightBtn(mode2v2Button, GameSessionConfig.SelectedMode == 2);
            HighlightBtn(modeZombieButton, GameSessionConfig.SelectedMode == 3);

            // Map name (supports all 267 maps via MapArchiveCatalog)
            if (mapPrevButton != null) mapPrevButton.gameObject.SetActive(practice);
            if (mapNextButton != null) mapNextButton.gameObject.SetActive(practice);
            if (mapNameText != null)
            {
                mapNameText.color = new Color(0.28f, 0.14f, 0.04f, 1f);
                if (!practice)
                {
                    mapNameText.text = "Bản đồ: Ngẫu nhiên (10 chủ đề)";
                }
                else
                {
                    int mId = GameSessionConfig.SelectedMapId;
                    var entry = MapArchiveCatalog.GetEntryById(mId);
                    if (entry != null)
                    {
                        string tag = entry.hasSpecialTerrain ? " [Đặc biệt]" : "";
                        mapNameText.text = $"Map #{mId} — {MapArchiveCatalog.GetThemeDisplayName(entry.theme)}{tag}";
                    }
                    else
                    {
                        string title = $"Map #{mId}";
                        foreach (var m in MapSelectPanelController.FeaturedMaps)
                            if (m.mapId == mId) { title = m.title; break; }
                        mapNameText.text = title;
                    }
                }
            }

            // Spine avatars (Hero + Pet + Bomb)
            ApplyHeroSpine(playerHeroSpine, ResolvePlayerHeroAvatarId());
            EnsureAndApplyRoomCompanions();
            if (is2v2)
            {
                int allyHeroId = (GameSessionConfig.SelectedHeroId % 7) + 1;
                ApplyHeroSpine(teammateHeroSpine, ResolveDefaultHeroAvatarId(allyHeroId));
            }
        }

        private void EnsureAndApplyRoomCompanions()
        {
            if (playerHeroSpine == null || rosterCatalog == null) return;
            var parent = playerHeroSpine.transform.parent;
            var heroRt = playerHeroSpine.GetComponent<RectTransform>();
            Vector2 heroPos = heroRt != null ? heroRt.anchoredPosition : Vector2.zero;

            if (playerPetSpine == null && parent != null)
            {
                var petGo = new GameObject("PlayerPetSpine", typeof(RectTransform));
                petGo.transform.SetParent(parent, false);
                var rt = petGo.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(140f, 140f);
                playerPetSpine = petGo.AddComponent<SkeletonGraphic>();
                playerPetSpine.raycastTarget = false;
            }
            if (playerBombSpine == null && parent != null)
            {
                var bombGo = new GameObject("PlayerBombSpine", typeof(RectTransform));
                bombGo.transform.SetParent(parent, false);
                var rt = bombGo.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(110f, 110f);
                playerBombSpine = bombGo.AddComponent<SkeletonGraphic>();
                playerBombSpine.raycastTarget = false;
            }

            // Authentic APK RoomTeamScene (reference images (1).jpeg):
            // 1. UFO hoverboard sits centered underneath; hide grey rectangular Pedestal when UFO is shown
            Vector2 baseCenter = new Vector2(0f, 0f);
            bool hasActiveUfo = false;
            if (parent != null)
            {
                var pedestalTf = parent.Find("Pedestal");
                var ufoTf = parent.Find("PlayerUfoSpine");
                int activeUfoId = UfoManager.ResolveRoomPreviewUfoId();
                if (activeUfoId <= 0)
                {
                    if (ufoTf != null) ufoTf.gameObject.SetActive(false);
                    if (pedestalTf != null) pedestalTf.gameObject.SetActive(true);
                }
                else
                {
                    var ufoCtrl = FindFirstObjectByType<UfoAndChooseEquipController>(FindObjectsInactive.Include);
                    SkeletonDataAsset ufoAsset = (ufoCtrl != null && ufoCtrl.ufoSkeletons != null && activeUfoId >= 1 && activeUfoId <= ufoCtrl.ufoSkeletons.Length)
                        ? ufoCtrl.ufoSkeletons[activeUfoId - 1]
                        : null;
                    if (ufoAsset != null)
                    {
                        SkeletonGraphic ufoGraphic;
                        if (ufoTf == null)
                        {
                            var uGo = new GameObject("PlayerUfoSpine", typeof(RectTransform));
                            uGo.transform.SetParent(parent, false);
                            ufoGraphic = uGo.AddComponent<SkeletonGraphic>();
                            ufoGraphic.raycastTarget = false;
                        }
                        else
                        {
                            ufoGraphic = ufoTf.GetComponent<SkeletonGraphic>();
                        }
                        if (ufoGraphic != null)
                        {
                            var rt = ufoGraphic.GetComponent<RectTransform>();
                            rt.anchoredPosition = baseCenter + new Vector2(0f, -38f);
                            rt.sizeDelta = new Vector2(210f, 150f);
                            rt.localScale = new Vector3(0.92f, 0.92f, 1f);
                            ufoGraphic.transform.SetSiblingIndex(0);

                            ufoGraphic.gameObject.SetActive(true);
                            ufoGraphic.startingAnimation = null;
                            ufoGraphic.skeletonDataAsset = ufoAsset;
                            if (spineUiMaterial != null) ufoGraphic.material = spineUiMaterial;
                            ufoGraphic.Initialize(true);
                            if (ufoGraphic.AnimationState != null && ufoGraphic.SkeletonData != null)
                            {
                                string anim = ufoGraphic.SkeletonData.FindAnimation("Idle") != null ? "Idle" :
                                    (ufoGraphic.SkeletonData.Animations.Count > 0 ? ufoGraphic.SkeletonData.Animations.Items[0].Name : "");
                                if (!string.IsNullOrEmpty(anim)) ufoGraphic.AnimationState.SetAnimation(0, anim, true);
                            }
                            hasActiveUfo = true;
                        }
                    }
                    else if (ufoTf != null)
                    {
                        ufoTf.gameObject.SetActive(false);
                    }
                    if (pedestalTf != null) pedestalTf.gameObject.SetActive(!hasActiveUfo);
                }
            }

            // 2. Hero stands center-top on the UFO platform
            if (heroRt != null)
            {
                heroRt.anchoredPosition = baseCenter + new Vector2(0f, 6f);
                heroRt.localScale = new Vector3(0.85f, 0.85f, 1f);
            }

            // 3. Bomb stands on LEFT side of the UFO platform (exact APK CanvasAvatarUI)
            if (playerBombSpine != null)
            {
                int bombId = Mathf.Clamp(GameSessionConfig.SelectedBombId, 1, 69);
                var bombAsset = rosterCatalog.GetBombSkeleton(bombId);
                if (bombAsset != null)
                {
                    playerBombSpine.gameObject.SetActive(true);
                    playerBombSpine.startingAnimation = null;
                    playerBombSpine.skeletonDataAsset = bombAsset;
                    if (spineUiMaterial != null) playerBombSpine.material = spineUiMaterial;
                    playerBombSpine.Initialize(true);
                    if (playerBombSpine.AnimationState != null && playerBombSpine.SkeletonData != null)
                    {
                        string anim = playerBombSpine.SkeletonData.FindAnimation("Idle") != null ? "Idle" :
                            (playerBombSpine.SkeletonData.Animations.Count > 0 ? playerBombSpine.SkeletonData.Animations.Items[0].Name : "");
                        if (!string.IsNullOrEmpty(anim)) playerBombSpine.AnimationState.SetAnimation(0, anim, true);
                    }
                    var bombRt = playerBombSpine.GetComponent<RectTransform>();
                    if (bombRt != null)
                    {
                        bombRt.anchoredPosition = baseCenter + new Vector2(-62f, -4f);
                        bombRt.localScale = new Vector3(0.55f, 0.55f, 1f);
                    }
                }
            }

            // 4. Pet stands on RIGHT side of the UFO platform (hidden when Pet 0)
            if (playerPetSpine != null)
            {
                int petId = GameSessionConfig.SelectedPetId;
                if (petId <= 0)
                {
                    playerPetSpine.gameObject.SetActive(false);
                }
                else
                {
                    petId = Mathf.Clamp(petId, 1, 11);
                    int petLv = PlayerEconomy.GetPetLevel(petId);
                    int targetPetId = BoomBa.Player.PetFollower.ResolveActivePetVisualId(petId, petLv);

                    var petAsset = rosterCatalog.GetPetSkeleton(targetPetId) ?? rosterCatalog.GetPetSkeleton(petId);
                    if (petAsset != null)
                    {
                        playerPetSpine.gameObject.SetActive(true);
                        playerPetSpine.startingAnimation = null;
                        playerPetSpine.skeletonDataAsset = petAsset;
                        if (spineUiMaterial != null) playerPetSpine.material = spineUiMaterial;
                        playerPetSpine.Initialize(true);
                        if (playerPetSpine.AnimationState != null && playerPetSpine.SkeletonData != null)
                        {
                            string anim = playerPetSpine.SkeletonData.FindAnimation("Idle_Down_Pet") != null ? "Idle_Down_Pet" :
                                (playerPetSpine.SkeletonData.FindAnimation("Idle_Down") != null ? "Idle_Down" :
                                (playerPetSpine.SkeletonData.Animations.Count > 0 ? playerPetSpine.SkeletonData.Animations.Items[0].Name : ""));
                            if (!string.IsNullOrEmpty(anim)) playerPetSpine.AnimationState.SetAnimation(0, anim, true);
                        }
                        var petRt = playerPetSpine.GetComponent<RectTransform>();
                        if (petRt != null)
                        {
                            petRt.anchoredPosition = baseCenter + new Vector2(62f, -2f);
                            petRt.localScale = new Vector3(0.55f, 0.55f, 1f);
                        }
                    }
                    else
                    {
                        playerPetSpine.gameObject.SetActive(false);
                    }
                }
            }

            // Ensure BossCrown stays in front of UFO bottom-center edge (matching APK reference)
            if (parent != null)
            {
                var crownTf = parent.Find("BossCrown");
                if (crownTf != null) crownTf.SetAsLastSibling();
            }
        }

        private static void HighlightBtn(Button btn, bool active)
        {
            if (btn == null || btn.image == null) return;
            btn.image.color = active ? new Color(1f, 0.88f, 0.35f, 1f) : new Color(0.82f, 0.86f, 0.92f, 1f);
        }

        private int ResolvePlayerHeroAvatarId()
        {
            var skin = CosmeticBonusManager.GetActiveSkin();
            if (skin != null && skin.id > 0 && skin.characterId == GameSessionConfig.SelectedHeroId)
                return skin.id;
            return ResolveDefaultHeroAvatarId(GameSessionConfig.SelectedHeroId);
        }

        private static int ResolveDefaultHeroAvatarId(int heroId)
        {
            return heroId switch { 1 => 1, 2 => 11, 3 => 21, 4 => 31, 5 => 41, 6 => 51, 7 => 84, _ => 1 };
        }

        private void ApplyHeroSpine(SkeletonGraphic sg, int avatarId)
        {
            if (sg == null) return;
            SkeletonDataAsset asset = rosterCatalog != null ? rosterCatalog.GetHeroSkeleton(avatarId) : null;
            if (asset == null && _lobby != null && _lobby.heroCatalog != null)
            {
                int idx = Mathf.Clamp(GameSessionConfig.SelectedHeroId - 1, 0, _lobby.heroCatalog.Length - 1);
                asset = _lobby.heroCatalog[idx] != null ? _lobby.heroCatalog[idx].skeletonDataAsset : null;
            }
            if (asset == null) return;

            sg.skeletonDataAsset = asset;
            if (spineUiMaterial != null) sg.material = spineUiMaterial;
            sg.Initialize(true);
            if (sg.AnimationState != null && sg.SkeletonData != null)
            {
                string anim = sg.SkeletonData.FindAnimation("Idle_Down") != null ? "Idle_Down" :
                    (sg.SkeletonData.Animations.Count > 0 ? sg.SkeletonData.Animations.Items[0].Name : "");
                if (!string.IsNullOrEmpty(anim)) sg.AnimationState.SetAnimation(0, anim, true);
            }
        }
    }
}
