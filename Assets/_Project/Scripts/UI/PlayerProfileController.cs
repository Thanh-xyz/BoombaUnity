using BoomBa.Core;
using BoomBa.Data;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class PlayerProfileController : MonoBehaviour
    {
        [Header("InfoPlayerCommon")]
        public GameObject infoPanelRoot;
        public Button closeButton;
        public Image avatarImage;
        public Button changeAvatarButton;
        public Text playerNameText;
        public Button changeNameButton;
        public Text playerIdText;
        public Text levelText;
        public Image expFillImage;
        public Text expText;
        public SkeletonGraphic heroSpine;
        public FullEquipRosterCatalog rosterCatalog;
        public Material spineUiMaterial;

        [Header("PanelRank (Right)")]
        public Image rankTierBanner;
        public Image rankBadgeIcon;
        public Text rankNameText;
        public Text trophyText;
        public Text winsText;
        public Text streakText;
        public Text clanNameText;

        [Header("Friend-Only Controls")]
        public GameObject friendActionsGroup;
        public Text intimacyText;
        public Button friendGiftButton;
        public Button friendMarryButton;
        public Button friendDivorceButton;

        [Header("PopupChangeAvatar (33 avatars)")]
        public GameObject popupChangeAvatarRoot;
        public Transform avatarGridContent;
        public Button avatarCloseButton;

        [Header("PopupChangeName")]
        public GameObject popupChangeNameRoot;
        public Text currentNameLabel;
        public InputField newNameInput;
        public Button confirmChangeNameButton;
        public Button changeNameCloseButton;
        public Text changeNameFeedbackText;

        [Header("Sprites")]
        public Sprite[] userAvatarSprites; // 33 (ico_avatar_0..32)
        public Sprite[] rankLargeSprites;  // 34
        public Sprite[] rankTierBanners;   // 7

        private LobbySceneController _lobby;
        private bool _viewingSelf = true;
        private int _viewingFriendId;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (changeAvatarButton != null) changeAvatarButton.onClick.AddListener(OpenChangeAvatar);
            if (changeNameButton != null) changeNameButton.onClick.AddListener(OpenChangeName);

            if (avatarCloseButton != null) avatarCloseButton.onClick.AddListener(() => { if (popupChangeAvatarRoot != null) popupChangeAvatarRoot.SetActive(false); });
            if (changeNameCloseButton != null) changeNameCloseButton.onClick.AddListener(() => { if (popupChangeNameRoot != null) popupChangeNameRoot.SetActive(false); });
            if (confirmChangeNameButton != null) confirmChangeNameButton.onClick.AddListener(OnConfirmChangeName);

            if (friendGiftButton != null) friendGiftButton.onClick.AddListener(() => _lobby?.friendsPanel?.OpenGiveGiftPopup(_viewingFriendId));
            if (friendMarryButton != null) friendMarryButton.onClick.AddListener(() => _lobby?.friendsPanel?.OpenMarriesPopup(_viewingFriendId));
            if (friendDivorceButton != null) friendDivorceButton.onClick.AddListener(() =>
            {
                _lobby?.PlayClick();
                SocialManager.Divorce();
                RefreshView();
            });

            BuildAvatarGrid();
            if (popupChangeAvatarRoot != null) popupChangeAvatarRoot.SetActive(false);
            if (popupChangeNameRoot != null) popupChangeNameRoot.SetActive(false);
        }

        public void OpenMyProfile()
        {
            _viewingSelf = true;
            _viewingFriendId = 0;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            if (popupChangeAvatarRoot != null) popupChangeAvatarRoot.SetActive(false);
            if (popupChangeNameRoot != null) popupChangeNameRoot.SetActive(false);
            RefreshView();
        }

        public void OpenFriendProfile(int friendId)
        {
            _viewingSelf = false;
            _viewingFriendId = friendId;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            if (popupChangeAvatarRoot != null) popupChangeAvatarRoot.SetActive(false);
            if (popupChangeNameRoot != null) popupChangeNameRoot.SetActive(false);
            RefreshView();
        }

        public void RefreshView()
        {
            if (_viewingSelf)
            {
                string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
                int avaId = GameSessionConfig.SelectedAvatarIconId;
                var rank = RankSystem.GetCurrentRank();
                string clanName = ClanManager.HasClan
                    ? ClanManager.ClanName
                    : "Chưa có";

                ApplyAvatar(avaId);
                if (playerNameText != null) playerNameText.text = pName;
                if (playerIdText != null) playerIdText.text = "ID: 100001";
                if (levelText != null) levelText.text = $"Lv.{PlayerEconomy.UserLevel}";
                int req = Mathf.Max(1, PlayerEconomy.ExpUserUpLevel(PlayerEconomy.UserLevel));
                if (expText != null) expText.text = $"{PlayerEconomy.UserExp}/{req}";
                if (expFillImage != null) expFillImage.fillAmount = Mathf.Clamp01((float)PlayerEconomy.UserExp / req);

                ApplyRankInfo(rank.id, rank.name, RankSystem.Trophy, RankSystem.PvpWins, RankSystem.WinStreak, clanName);
                ApplyHeroSpine(ResolveHeroAvatarId(GameSessionConfig.SelectedHeroId));

                if (changeAvatarButton != null) changeAvatarButton.interactable = true;
                if (changeNameButton != null) changeNameButton.gameObject.SetActive(true);
                if (friendActionsGroup != null) friendActionsGroup.SetActive(false);
            }
            else
            {
                var f = SocialManager.GetFriendById(_viewingFriendId);
                if (f == null) return;
                var rk = RankSystem.GetRankById(f.rankId) ?? RankSystem.GetCurrentRank();

                ApplyAvatar(f.avatarId);
                if (playerNameText != null) playerNameText.text = f.isSpouse ? $"{f.name} ♥" : f.name;
                if (playerIdText != null) playerIdText.text = $"ID: {100000 + f.id}";
                if (levelText != null) levelText.text = $"Lv.{f.level}";
                if (expText != null) expText.text = "—";
                if (expFillImage != null) expFillImage.fillAmount = Mathf.Clamp01(RankSystem.WinRatePercent / 100f);

                string clanName = ClanManager.HasClan ? ClanManager.ClanName : "Chưa có";
                ApplyRankInfo(rk.id, rk.name, f.trophy, Mathf.RoundToInt(RankSystem.WinRatePercent), f.id % 5, clanName);
                ApplyHeroSpine(ResolveHeroAvatarId((f.id % 7) + 1));

                if (changeAvatarButton != null) changeAvatarButton.interactable = false;
                if (changeNameButton != null) changeNameButton.gameObject.SetActive(false);
                if (friendActionsGroup != null) friendActionsGroup.SetActive(true);
                if (intimacyText != null) intimacyText.text = $"Thân mật: {f.intimacy}";
                if (friendMarryButton != null) friendMarryButton.gameObject.SetActive(!f.isSpouse && SocialManager.SpouseFriendId <= 0);
                if (friendDivorceButton != null) friendDivorceButton.gameObject.SetActive(f.isSpouse);
            }
        }

        private void ApplyAvatar(int avatarId)
        {
            if (avatarImage != null && userAvatarSprites != null && userAvatarSprites.Length > 0)
            {
                avatarImage.sprite = userAvatarSprites[Mathf.Clamp(avatarId, 0, userAvatarSprites.Length - 1)];
                avatarImage.preserveAspect = true;
            }
        }

        private void ApplyRankInfo(int rankId, string rankName, int trophy, int wins, int streak, string clan)
        {
            int rIdx = Mathf.Clamp(rankId - 1, 0, 33);
            int tIdx = Mathf.Clamp(RankSystem.GetRankTierIndex(rankId) - 1, 0, 6);
            if (rankBadgeIcon != null && rankLargeSprites != null && rIdx < rankLargeSprites.Length)
            {
                rankBadgeIcon.sprite = rankLargeSprites[rIdx];
                rankBadgeIcon.preserveAspect = true;
            }
            if (rankTierBanner != null && rankTierBanners != null && tIdx < rankTierBanners.Length)
            {
                rankTierBanner.sprite = rankTierBanners[tIdx];
                rankTierBanner.preserveAspect = true;
            }
            if (rankNameText != null) rankNameText.text = rankName;
            if (trophyText != null) trophyText.text = trophy.ToString("N0");
            if (winsText != null) winsText.text = $"Thắng: {wins}";
            if (streakText != null) streakText.text = $"Chuỗi thắng: {streak}";
            if (clanNameText != null) clanNameText.text = $"Bang hội: {clan}";
        }

        public void OpenChangeAvatar()
        {
            if (!_viewingSelf || popupChangeAvatarRoot == null) return;
            _lobby?.PlayClick();
            popupChangeAvatarRoot.SetActive(true);
            popupChangeAvatarRoot.transform.SetAsLastSibling();
        }

        public static bool IsAvatarUnlocked(int avatarId)
        {
            if (avatarId < 0) return false;
            if (avatarId == 0 || avatarId == 1) return true;
            if (PlayerPrefs.GetInt($"BoomBa_AvatarUnlocked_{avatarId}", 0) == 1) return true;
            if (avatarId <= 7 && PlayerEconomy.GetHeroLevel(avatarId) > 1) return true;
            return false;
        }

        public static void UnlockAvatar(int avatarId)
        {
            if (avatarId < 0) return;
            PlayerPrefs.SetInt($"BoomBa_AvatarUnlocked_{avatarId}", 1);
            PlayerPrefs.Save();
        }

        public static bool TrySelectAvatar(int avatarId, out string message)
        {
            if (!IsAvatarUnlocked(avatarId))
            {
                message = "Ảnh đại diện chưa mở khóa!";
                return false;
            }
            SocialManager.SetAvatarIcon(avatarId);
            message = "Đã đổi ảnh đại diện!";
            return true;
        }

        public void SelectAvatar(int avatarId)
        {
            _lobby?.PlayClick();
            if (!TrySelectAvatar(avatarId, out _)) return;
            if (popupChangeAvatarRoot != null) popupChangeAvatarRoot.SetActive(false);
            RefreshView();
            _lobby?.RefreshAll();
        }

        public void OpenChangeName()
        {
            if (!_viewingSelf || popupChangeNameRoot == null) return;
            _lobby?.PlayClick();
            if (currentNameLabel != null)
                currentNameLabel.text = $"Tên hiện tại: {(string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName)}";
            if (newNameInput != null) newNameInput.text = "";
            if (changeNameFeedbackText != null) changeNameFeedbackText.text = "";
            popupChangeNameRoot.SetActive(true);
            popupChangeNameRoot.transform.SetAsLastSibling();
        }

        private void OnConfirmChangeName()
        {
            _lobby?.PlayClick();
            string candidate = newNameInput != null ? newNameInput.text : "";
            if (SocialManager.TryChangeName(candidate, out string msg))
            {
                if (changeNameFeedbackText != null) changeNameFeedbackText.text = msg;
                if (popupChangeNameRoot != null) popupChangeNameRoot.SetActive(false);
                RefreshView();
                _lobby?.RefreshAll();
            }
            else
            {
                if (changeNameFeedbackText != null) changeNameFeedbackText.text = msg;
            }
        }

        private void BuildAvatarGrid()
        {
            if (avatarGridContent == null || userAvatarSprites == null) return;
            for (int i = avatarGridContent.childCount - 1; i >= 0; i--)
                Destroy(avatarGridContent.GetChild(i).gameObject);

            for (int i = 0; i < userAvatarSprites.Length; i++)
            {
                int id = i;
                bool unlocked = IsAvatarUnlocked(id);
                var g = new GameObject($"Ava_{id}");
                g.transform.SetParent(avatarGridContent, false);
                var img = g.AddComponent<Image>();
                img.sprite = userAvatarSprites[i];
                img.preserveAspect = true;
                img.color = unlocked ? Color.white : new Color(0.45f, 0.45f, 0.45f, 0.85f);
                var btn = g.AddComponent<Button>();
                btn.targetGraphic = img;
                btn.interactable = unlocked;
                btn.onClick.AddListener(() => SelectAvatar(id));
            }
        }

        private static int ResolveHeroAvatarId(int heroId)
        {
            return heroId switch { 1 => 1, 2 => 11, 3 => 21, 4 => 31, 5 => 41, 6 => 51, 7 => 84, _ => 1 };
        }

        private void ApplyHeroSpine(int avatarId)
        {
            if (heroSpine == null) return;
            SkeletonDataAsset asset = rosterCatalog != null ? rosterCatalog.GetHeroSkeleton(avatarId) : null;
            if (asset == null) return;
            heroSpine.skeletonDataAsset = asset;
            if (spineUiMaterial != null) heroSpine.material = spineUiMaterial;
            heroSpine.Initialize(true);
            if (heroSpine.AnimationState != null && heroSpine.SkeletonData != null)
            {
                string anim = heroSpine.SkeletonData.FindAnimation("Idle_Down") != null ? "Idle_Down" :
                    (heroSpine.SkeletonData.Animations.Count > 0 ? heroSpine.SkeletonData.Animations.Items[0].Name : "");
                if (!string.IsNullOrEmpty(anim)) heroSpine.AnimationState.SetAnimation(0, anim, true);
            }
        }
    }
}
