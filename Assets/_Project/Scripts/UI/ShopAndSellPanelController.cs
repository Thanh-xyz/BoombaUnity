using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Core;
using BoomBa.Data;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    [Serializable]
    public class ConsumeItemEntry
    {
        public int id;
        public string name;
        public string note;
        public int pricetype; // 0 = Gem, 1 = Gold
        public int price;
        public int rank;
    }

    [Serializable]
    public class PayOffEntry
    {
        public int type;
        public int rank;
        public int gold;
    }

    public class ShopAndSellPanelController : MonoBehaviour
    {
        public enum ShopCategory { Consume = 0, Bomb = 1, Hero = 2, Pet = 3, Gadget = 4, Sell = 5 }
        public enum InventoryFilterTab { All = 0, Consumable = 1, PetFood = 2, Material = 3, Fragment = 4 }

        public struct InventoryEntry
        {
            public InventoryFilterTab category;
            public int id;
            public string name;
            public int quantity;
            public bool usable;
        }

        public static List<InventoryEntry> CollectInventoryEntries(InventoryFilterTab filter)
        {
            EnsureLoaded();
            var list = new List<InventoryEntry>();

            if (filter == InventoryFilterTab.All || filter == InventoryFilterTab.Consumable)
            {
                if (_consumeItems != null)
                {
                    for (int i = 0; i < _consumeItems.Count; i++)
                    {
                        var item = _consumeItems[i];
                        if (item == null) continue;
                        int qty = GetItemQty(item.id);
                        if (qty <= 0) continue;
                        list.Add(new InventoryEntry
                        {
                            category = InventoryFilterTab.Consumable,
                            id = item.id,
                            name = string.IsNullOrWhiteSpace(item.name) ? $"Vật phẩm #{item.id}" : item.name.Trim(),
                            quantity = qty,
                            usable = item.id == 8
                        });
                    }
                }
            }

            if (filter == InventoryFilterTab.All || filter == InventoryFilterTab.PetFood)
            {
                for (int fid = 1; fid <= 20; fid++)
                {
                    int qty = PlayerPrefs.GetInt("BoomBa_FruitQty_" + fid, 0);
                    if (qty <= 0) continue;
                    list.Add(new InventoryEntry
                    {
                        category = InventoryFilterTab.PetFood,
                        id = fid,
                        name = PetFoodPanelController.GetFruitName(fid),
                        quantity = qty,
                        usable = false
                    });
                }
            }

            if (filter == InventoryFilterTab.All || filter == InventoryFilterTab.Material)
            {
                string[] matNames = { "Khoáng sản Bạc", "Khoáng sản Vàng", "Khoáng sản Kim Cương" };
                for (int tier = 1; tier <= 3; tier++)
                {
                    int qty = CraftPanelController.GetMatQty(tier);
                    if (qty <= 0) continue;
                    list.Add(new InventoryEntry
                    {
                        category = InventoryFilterTab.Material,
                        id = tier,
                        name = matNames[tier - 1],
                        quantity = qty,
                        usable = false
                    });
                }
            }

            if (filter == InventoryFilterTab.All || filter == InventoryFilterTab.Fragment)
            {
                for (int pid = 1; pid <= 11; pid++)
                {
                    int qty = PlayerPrefs.GetInt($"BoomBa_PetFrag_{pid}", 0);
                    if (qty <= 0) continue;
                    var pet = HeroDatabaseLoader.GetPetById(pid);
                    string pName = pet != null && !string.IsNullOrWhiteSpace(pet.name) ? pet.name.Trim() : $"Pet #{pid}";
                    list.Add(new InventoryEntry
                    {
                        category = InventoryFilterTab.Fragment,
                        id = pid,
                        name = $"Mảnh {pName}",
                        quantity = qty,
                        usable = false
                    });
                }
            }

            return list;
        }

        public static bool ValidateShopPurchase(bool alreadyOwned, bool isGadgetFull, bool isNotForSale, int cost, int currentBalance, bool isGold, out string reason)
        {
            if (isNotForSale)
            {
                reason = "Vật phẩm hiện không mở bán!";
                return false;
            }
            if (alreadyOwned)
            {
                reason = "Bạn đã sở hữu vật phẩm này!";
                return false;
            }
            if (isGadgetFull)
            {
                reason = "Kho Phụ kiện đã đầy!";
                return false;
            }
            if (cost < 0 || currentBalance < cost)
            {
                reason = isGold ? "Không đủ Vàng!" : "Không đủ Kim cương!";
                return false;
            }
            reason = string.Empty;
            return true;
        }

        // Authentic APK ItemConsumeModel.cs:17-19: item 19 = TRANS_LEVEL_BOMB, item 20 = TRANS_LEVEL_GADGET
        public static bool TryTransferBombLevel(int fromBombId, int toBombId, out string message)
        {
            const int transferItemId = 19;
            if (GetItemQty(transferItemId) <= 0)
            {
                message = "Không đủ Thẻ Chuyển Cấp Bom (id 19)!";
                return false;
            }
            if (fromBombId <= 0 || toBombId <= 0 || fromBombId == toBombId ||
                GameDatabaseLoader.GetBombById(fromBombId) == null || GameDatabaseLoader.GetBombById(toBombId) == null)
            {
                message = "Bom đích không hợp lệ!";
                return false;
            }
            int fromLv = PlayerEconomy.GetBombLevel(fromBombId);
            int toLv = PlayerEconomy.GetBombLevel(toBombId);
            if (fromLv <= toLv)
            {
                message = "Cấp Bom nguồn phải cao hơn Bom đích!";
                return false;
            }
            SetItemQty(transferItemId, GetItemQty(transferItemId) - 1);
            PlayerPrefs.SetInt("BoomBa_BombLv_" + toBombId, fromLv);
            PlayerPrefs.SetInt("BoomBa_BombLv_" + fromBombId, 1);
            PlayerPrefs.Save();
            message = $"Đã chuyển Lv.{fromLv} từ Bom #{fromBombId} sang Bom #{toBombId}!";
            return true;
        }

        public static bool TryTransferGadgetLevel(int fromGadgetId, int toGadgetId, out string message)
        {
            const int transferItemId = 20;
            if (GetItemQty(transferItemId) <= 0)
            {
                message = "Không đủ Thẻ Chuyển Cấp Thiết Bị (id 20)!";
                return false;
            }
            if (fromGadgetId <= 0 || toGadgetId <= 0 || fromGadgetId == toGadgetId ||
                GadgetManager.GetGadgetDb(fromGadgetId) == null || GadgetManager.GetGadgetDb(toGadgetId) == null)
            {
                message = "Thiết bị đích không hợp lệ!";
                return false;
            }
            int fromLv = GadgetManager.GetGadgetLevel(fromGadgetId);
            int toLv = GadgetManager.GetGadgetLevel(toGadgetId);
            if (fromLv <= toLv)
            {
                message = "Cấp Thiết bị nguồn phải cao hơn Thiết bị đích!";
                return false;
            }
            SetItemQty(transferItemId, GetItemQty(transferItemId) - 1);
            PlayerPrefs.SetInt("BoomBa_GadgetLv_" + toGadgetId, fromLv);
            PlayerPrefs.SetInt("BoomBa_GadgetLv_" + fromGadgetId, 1);
            PlayerPrefs.Save();
            message = $"Đã chuyển Lv.{fromLv} từ Thiết bị #{fromGadgetId} sang Thiết bị #{toGadgetId}!";
            return true;
        }

        public static bool TryOpenGiftBox(int boxItemId, int chosenTargetId, out string message)
        {
            if (boxItemId != 7 && boxItemId != 25 && boxItemId != 26 && boxItemId != 27 && boxItemId != 37)
            {
                message = "Vật phẩm này không phải hộp quà hoặc trứng!";
                return false;
            }
            if (GetItemQty(boxItemId) <= 0)
            {
                message = "Không đủ hộp quà trong túi!";
                return false;
            }
            if (chosenTargetId <= 0)
            {
                message = "Đã hủy chọn quà — kho vật phẩm được bảo toàn!";
                return false;
            }

            if (boxItemId == 7 || boxItemId == 27)
            {
                if (HeroDatabaseLoader.GetPetById(chosenTargetId) == null)
                {
                    message = "Thú cưng không tồn tại trong dữ liệu gốc!";
                    return false;
                }
                SetItemQty(boxItemId, GetItemQty(boxItemId) - 1);
                string fragKey = $"BoomBa_PetFrag_{chosenTargetId}";
                PlayerPrefs.SetInt(fragKey, PlayerPrefs.GetInt(fragKey, 0) + 10);
                PlayerPrefs.Save();
                message = $"Đã nhận +10 Mảnh Pet #{chosenTargetId}!";
                return true;
            }

            if (boxItemId == 25 || boxItemId == 37)
            {
                var skins = CosmeticBonusManager.GetAllSkins();
                bool exists = false;
                for (int i = 0; i < skins.Count; i++)
                    if (skins[i].id == chosenTargetId) { exists = true; break; }
                if (!exists)
                {
                    message = "Trang phục không tồn tại trong dữ liệu gốc!";
                    return false;
                }
                SetItemQty(boxItemId, GetItemQty(boxItemId) - 1);
                string cKey = $"BoomBa_CosmeticFrag_{chosenTargetId}";
                PlayerPrefs.SetInt(cKey, PlayerPrefs.GetInt(cKey, 0) + 10);
                PlayerPrefs.Save();
                message = $"Đã nhận +10 Mảnh Trang phục #{chosenTargetId}!";
                return true;
            }

            if (boxItemId == 26)
            {
                if (GameDatabaseLoader.GetBombById(chosenTargetId) == null)
                {
                    message = "Bom không tồn tại trong dữ liệu gốc!";
                    return false;
                }
                SetItemQty(boxItemId, GetItemQty(boxItemId) - 1);
                EquipPanelController.SetBombOwned(chosenTargetId, true);
                PlayerPrefs.Save();
                message = $"Đã nhận Bom #{chosenTargetId}!";
                return true;
            }

            message = "Không thể mở hộp quà!";
            return false;
        }

        public static bool TryUseInventoryItem(InventoryFilterTab category, int id, int requestedQty, out string message)
        {
            if (requestedQty <= 0)
            {
                message = "Số lượng sử dụng không hợp lệ!";
                return false;
            }

            if (category == InventoryFilterTab.Consumable && id == 8)
            {
                int current = GetItemQty(id);
                if (current <= 0)
                {
                    message = "Không đủ Bình Thể Lực!";
                    return false;
                }
                int useCount = Mathf.Min(requestedQty, current);
                int used = 0;
                for (int i = 0; i < useCount; i++)
                {
                    if (!PlayerEconomy.TryUseStaminaPotion(1)) break;
                    used++;
                }
                if (used <= 0)
                {
                    message = "Thể lực đã đầy hoặc không thể dùng Bình Thể Lực lúc này!";
                    return false;
                }
                message = $"Đã dùng x{used} Bình Thể Lực (+{used * 20} Thể lực)!";
                return true;
            }

            message = category switch
            {
                InventoryFilterTab.PetFood => "Vào mục Cho Pet Ăn để sử dụng trái cây!",
                InventoryFilterTab.Material => "Vào Lò Chế Tạo để sử dụng khoáng sản!",
                InventoryFilterTab.Fragment => "Vào Trang Bị → Thú Cưng để nâng sao!",
                _ => "Vật phẩm này dùng trong trận đấu hoặc nâng cấp!"
            };
            return false;
        }

        private const string KeyItemQtyPrefix = "BoomBa_ConsumeQty_";

        [Serializable] private class ConsumeWrapper { public ConsumeItemEntry[] items; }
        [Serializable] private class PayOffWrapper { public PayOffEntry[] items; }

        [Header("Legacy / Shared")]
        public Button tabBuyButton;
        public Button tabSellButton;
        public Button closeButton;
        public Text[] rowTexts;
        public Button[] rowActionButtons;
        public Text statusText;
        public AudioClip cashClip;

        [Header("UI_03 Exact PopupShop Layout")]
        public bool useExactYamlLayout;
        public Button backdropCloseButton;
        public Text roofGoldText;
        public Text roofGemText;
        public Button[] verticalTabButtons; // 6 tabs: Tiêu hao, Bom, Nhân vật, Thú cưng, Phụ kiện, Thanh lý
        public Sprite tabOnSprite;
        public Sprite tabOffSprite;
        public RectTransform gridContentRoot;
        public ScrollRect gridScrollRect;
        public Text bottomRefreshLabel;
        public Text bottomTimerText;
        public Button refreshShopButton;

        [Header("PopupBuyItem / PopupSellItem Modal")]
        public GameObject tradeModalRoot;
        public Text modalTitleText;
        public Text modalDescText;
        public Image modalItemIcon;
        public Button modalMinusButton;
        public Button modalPlusButton;
        public Text modalQtyText;
        public Image modalCurrencyIcon;
        public Text modalTotalCostText;
        public Button modalConfirmButton;
        public Text modalConfirmLabel;
        public Button modalCloseButton;

        [Header("Shop Art Assets")]
        public Sprite shopItemBgSprite;
        public Sprite priceLabelSprite;
        public Sprite levelBadgeSprite;
        public Sprite goldIconSprite;
        public Sprite gemIconSprite;
        public Sprite[] rankBorderSprites;
        public Sprite[] consumeIconSprites;
        public Sprite[] gadgetIconSprites;

        private static List<ConsumeItemEntry> _consumeItems;
        private static Dictionary<(int type, int rank), int> _payOffTable;
        private LobbySceneController _lobby;
        private ShopCategory _activeCat = ShopCategory.Consume;

        // Current modal state
        private bool _modalIsSell;
        private int _modalItemId;
        private string _modalItemName;
        private int _modalUnitPrice;
        private bool _modalIsGold;
        private int _modalQty = 1;
        private int _modalMaxQty = 99;
        private Sprite _modalIcon;
        private Action<int> _modalOnConfirm;
        private int _shopRotationSeed;
        private float _refreshCountdownSec = 3f * 3600f - 15f;

        public int ShopRotationSeed => _shopRotationSeed;

        private static void EnsureLoaded()
        {
            if (_consumeItems == null)
            {
                _consumeItems = new List<ConsumeItemEntry>();
                string p = BoomBa.Core.BoomBaAssetPaths.ResolveAssetPath("Database", "item_consume.txt");
                if (File.Exists(p))
                {
                    try
                    {
                        string raw = Sanitize(File.ReadAllText(p));
                        var w = JsonUtility.FromJson<ConsumeWrapper>("{\"items\":" + raw + "}");
                        if (w != null && w.items != null) _consumeItems.AddRange(w.items);
                    }
                    catch (Exception ex) { Debug.LogWarning($"[Shop] item_consume.txt error: {ex.Message}"); }
                }
            }

            if (_payOffTable == null)
            {
                _payOffTable = new Dictionary<(int, int), int>();
                string p = BoomBa.Core.BoomBaAssetPaths.ResolveAssetPath("Database", "thanhly.json");
                if (File.Exists(p))
                {
                    try
                    {
                        string raw = Sanitize(File.ReadAllText(p));
                        var w = JsonUtility.FromJson<PayOffWrapper>("{\"items\":" + raw + "}");
                        if (w != null && w.items != null)
                            foreach (var e in w.items) _payOffTable[(e.type, e.rank)] = e.gold;
                    }
                    catch (Exception ex) { Debug.LogWarning($"[Shop] thanhly.json error: {ex.Message}"); }
                }
            }

            // Seed starter sellable items ONCE only (never respawn infinitely in PopulateSellCards!)
            if (PlayerPrefs.GetInt("BoomBa_ShopStarterSeeded", 0) == 0 && _consumeItems != null)
            {
                PlayerPrefs.SetInt("BoomBa_ShopStarterSeeded", 1);
                for (int i = 0; i < Mathf.Min(4, _consumeItems.Count); i++)
                    if (GetItemQty(_consumeItems[i].id) == 0)
                        SetItemQty(_consumeItems[i].id, 3);
                PlayerPrefs.Save();
            }
        }

        private static string Sanitize(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "[]";
            if (raw[0] == '\uFEFF') raw = raw.Substring(1);
            return Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
        }

        public static int GetItemQty(int id) => UfoManager.GetConsumeItemQty(id);
        private static void SetItemQty(int id, int qty) => UfoManager.SetConsumeItemQty(id, qty);

        public static int GetSellGold(int rank)
        {
            return LookupSellGold(7, rank);
        }

        public static int LookupSellGold(int itemType, int rank)
        {
            EnsureLoaded();
            return _payOffTable != null && _payOffTable.TryGetValue((itemType, rank), out int gold)
                ? gold
                : 0;
        }

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (backdropCloseButton != null) backdropCloseButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });

            if (useExactYamlLayout && verticalTabButtons != null)
            {
                for (int i = 0; i < verticalTabButtons.Length; i++)
                {
                    int idx = i;
                    if (verticalTabButtons[idx] != null)
                        verticalTabButtons[idx].onClick.AddListener(() => SwitchCategory((ShopCategory)idx));
                }
                if (refreshShopButton != null)
                    refreshShopButton.onClick.AddListener(OnRefreshShopClicked);
                if (modalMinusButton != null) modalMinusButton.onClick.AddListener(() => AdjustModalQty(-1));
                if (modalPlusButton != null) modalPlusButton.onClick.AddListener(() => AdjustModalQty(1));
                if (modalConfirmButton != null) modalConfirmButton.onClick.AddListener(ConfirmTradeModal);
                if (modalCloseButton != null) modalCloseButton.onClick.AddListener(() => { _lobby?.PlayClick(); if (tradeModalRoot != null) tradeModalRoot.SetActive(false); });
                if (tradeModalRoot != null) tradeModalRoot.SetActive(false);
                return;
            }

            if (tabBuyButton != null) tabBuyButton.onClick.AddListener(() => SwitchCategory(ShopCategory.Consume));
            if (tabSellButton != null) tabSellButton.onClick.AddListener(() => SwitchCategory(ShopCategory.Sell));
        }

        public void SwitchCategory(ShopCategory cat)
        {
            _lobby?.PlayClick();
            _activeCat = cat;
            if (tradeModalRoot != null) tradeModalRoot.SetActive(false);
            RefreshView();
        }

        private void Update()
        {
            if (!gameObject.activeInHierarchy || !useExactYamlLayout) return;
            _refreshCountdownSec -= Time.deltaTime;
            if (_refreshCountdownSec <= 0f)
            {
                _refreshCountdownSec = 3f * 3600f;
                _shopRotationSeed++;
                if (_activeCat != ShopCategory.Sell) RefreshView();
            }
            if (bottomTimerText != null && bottomTimerText.gameObject.activeSelf)
                bottomTimerText.text = FormatCountdown(_refreshCountdownSec);
        }

        private static string FormatCountdown(float sec)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(sec));
            int h = total / 3600;
            int m = (total % 3600) / 60;
            int s = total % 60;
            return $"{h:00}:{m:00}:{s:00}";
        }

        public void OnRefreshShopClicked()
        {
            _lobby?.PlayClick();
            if (PlayerEconomy.TrySpendGem(10))
            {
                _shopRotationSeed++;
                _refreshCountdownSec = 3f * 3600f;
                _lobby?.PlaySfxClip(cashClip);
                _lobby?.RefreshAll();
                RefreshView();
            }
        }

        public void RefreshView()
        {
            EnsureLoaded();
            if (!useExactYamlLayout) return;

            if (roofGoldText != null) roofGoldText.text = PlayerEconomy.Gold.ToString("N0");
            if (roofGemText != null) roofGemText.text = PlayerEconomy.Gem.ToString("N0");

            // Update 6 vertical left tabs (tab_4_on / tab_4_off)
            if (verticalTabButtons != null)
            {
                for (int i = 0; i < verticalTabButtons.Length; i++)
                {
                    if (verticalTabButtons[i] == null) continue;
                    bool on = ((int)_activeCat == i);
                    var im = verticalTabButtons[i].GetComponent<Image>();
                    if (im != null)
                    {
                        im.sprite = on ? tabOnSprite : tabOffSprite;
                        im.color = Color.white;
                    }
                }
            }

            // Bottom refresh bar
            bool isSell = (_activeCat == ShopCategory.Sell);
            if (bottomRefreshLabel != null)
                bottomRefreshLabel.text = isSell ? "Túi đồ của bạn (Chọn vật phẩm để thanh lý lấy Vàng)" : "Tự động làm mới:";
            if (bottomTimerText != null)
            {
                bottomTimerText.gameObject.SetActive(!isSell);
                bottomTimerText.text = FormatCountdown(_refreshCountdownSec);
            }
            if (refreshShopButton != null)
                refreshShopButton.gameObject.SetActive(!isSell);

            if (gridContentRoot == null) return;
            for (int i = gridContentRoot.childCount - 1; i >= 0; i--)
                Destroy(gridContentRoot.GetChild(i).gameObject);

            switch (_activeCat)
            {
                case ShopCategory.Consume: PopulateConsumeCards(); break;
                case ShopCategory.Bomb: PopulateBombCards(); break;
                case ShopCategory.Hero: PopulateHeroCards(); break;
                case ShopCategory.Pet: PopulatePetCards(); break;
                case ShopCategory.Gadget: PopulateGadgetCards(); break;
                case ShopCategory.Sell: PopulateSellCards(); break;
            }
            if (gridScrollRect != null) gridScrollRect.verticalNormalizedPosition = 1f;
        }

        private void PopulateConsumeCards()
        {
            var sellableItems = new List<ConsumeItemEntry>();
            for (int i = 0; i < _consumeItems.Count; i++)
            {
                var candidate = _consumeItems[i];
                if (candidate.pricetype == 0 || candidate.price <= 0) continue;
                sellableItems.Add(candidate);
            }

            int totalItems = sellableItems.Count;
            if (totalItems == 0) return;
            int count = Mathf.Min(totalItems, 12);
            int offset = (_shopRotationSeed * 3) % totalItems;
            for (int i = 0; i < count; i++)
            {
                var item = sellableItems[(i + offset) % totalItems];
                bool isGold = item.pricetype == 1;
                Sprite ico = GetConsumeSprite(item.id);
                int owned = GetItemQty(item.id);
                int capId = item.id;
                string capName = item.name;
                string capNote = string.IsNullOrEmpty(item.note) ? "Vật phẩm tiêu hao hữu ích trong Boom Bá." : item.note;
                int capPrice = item.price;
                CreateShopItemCard(capName, ico, 1, owned, capPrice, isGold, false, () =>
                {
                    OpenTradeModal(false, capId, capName, capNote, ico, capPrice, isGold, 99, qty =>
                    {
                        int total = capPrice * qty;
                        bool paid = isGold ? PlayerEconomy.TrySpendGold(total) : PlayerEconomy.TrySpendGem(total);
                        if (paid)
                        {
                            SetItemQty(capId, GetItemQty(capId) + qty);
                            _lobby?.PlaySfxClip(cashClip);
                            _lobby?.RefreshAll();
                            RefreshView();
                        }
                    });
                });
            }
        }

        private void PopulateBombCards()
        {
            if (_lobby == null || _lobby.bombIcons == null || _lobby.bombIcons.Length == 0) return;
            int total = _lobby.bombIcons.Length;
            int count = Mathf.Min(total, 12);
            int offset = (_shopRotationSeed * 2) % total;
            for (int i = 0; i < count; i++)
            {
                int idx = (i + offset) % total;
                int bId = idx + 1;
                var bDb = GameDatabaseLoader.GetBombById(bId);
                string name = bDb != null ? bDb.name : $"Bom {bId}";
                int rank = bDb != null ? Mathf.Clamp(bDb.rank, 1, 5) : 1;
                int price = bDb != null && bDb.gold > 0
                    ? bDb.gold
                    : (bDb != null && bDb.price > 0 ? bDb.price : (25000 + idx * 5000));
                Sprite ico = _lobby.bombIcons[idx];
                CreateShopItemCard(name, ico, rank, PlayerEconomy.GetBombLevel(bId), price, true, false, () =>
                {
                    if (EquipPanelController.IsBombOwned(bId))
                    {
                        if (statusText != null) statusText.text = $"Đã sở hữu {name}.";
                        return;
                    }
                    OpenTradeModal(false, bId, name, $"Sở hữu/Mảnh nâng cấp {name} (ATK: {(bDb != null ? bDb.atk : 100)}).", ico, price, true, 1, qty =>
                    {
                        if (EquipPanelController.IsBombOwned(bId))
                        {
                            if (statusText != null) statusText.text = $"Đã sở hữu {name}.";
                            return;
                        }
                        if (PlayerEconomy.TrySpendGold(price))
                        {
                            PlayerPrefs.SetInt($"BoomBa_BombOwned_{bId}", 1);
                            PlayerPrefs.Save();
                            GameSessionConfig.SelectedBombId = bId;
                            _lobby?.PlaySfxClip(cashClip);
                            _lobby?.RefreshAll();
                            RefreshView();
                        }
                    });
                });
            }
        }

        private void PopulateHeroCards()
        {
            if (_lobby == null || _lobby.heroCatalog == null) return;
            int count = Mathf.Min(_lobby.heroCatalog.Length, 7);
            for (int i = 0; i < count; i++)
            {
                var h = _lobby.heroCatalog[i];
                if (h == null) continue;
                bool owned = EquipPanelController.IsHeroOwned(h.heroId);
                var hDb = GameDatabaseLoader.GetHeroById(h.heroId);
                int price = (hDb != null && hDb.price > 0) ? hDb.price : (200 + i * 100);
                string cardTitle = owned ? $"{h.characterName} (Đã sở hữu)" : h.characterName;
                CreateShopItemCard(cardTitle, h.portraitSprite, 4, PlayerEconomy.GetHeroLevel(h.heroId), price, false, false, () =>
                {
                    if (EquipPanelController.IsHeroOwned(h.heroId))
                    {
                        if (statusText != null) statusText.text = $"Đã sở hữu {h.characterName}.";
                        return;
                    }
                    OpenTradeModal(false, h.heroId, h.characterName, $"Kỹ năng: {h.skillName}. {h.skillDesc}", h.portraitSprite, price, false, 1, qty =>
                    {
                        if (EquipPanelController.IsHeroOwned(h.heroId))
                        {
                            if (statusText != null) statusText.text = $"Đã sở hữu {h.characterName}.";
                            return;
                        }
                        if (PlayerEconomy.TrySpendGem(price))
                        {
                            EquipPanelController.SetHeroOwned(h.heroId, true);
                            GameSessionConfig.SelectedHeroId = h.heroId;
                            _lobby?.PlaySfxClip(cashClip);
                            _lobby?.RefreshAll();
                            RefreshView();
                        }
                    });
                });
            }
        }

        private void PopulatePetCards()
        {
            if (_lobby == null || _lobby.petCatalog == null) return;
            int count = Mathf.Min(_lobby.petCatalog.Length, 10);
            for (int i = 0; i < count; i++)
            {
                var p = _lobby.petCatalog[i];
                if (p == null) continue;
                bool owned = EquipPanelController.IsPetOwned(p.id);
                int price = 150 + i * 50;
                string cardTitle = owned ? $"{p.petName} (Đã sở hữu)" : p.petName;
                CreateShopItemCard(cardTitle, p.icon, 3, PlayerEconomy.GetPetLevel(p.id), price, false, false, () =>
                {
                    if (EquipPanelController.IsPetOwned(p.id))
                    {
                        if (statusText != null) statusText.text = $"Đã sở hữu {p.petName}.";
                        return;
                    }
                    OpenTradeModal(false, p.id, p.petName, $"Kỹ năng: {p.skillName1}. {p.skillDesc1}", p.icon, price, false, 1, qty =>
                    {
                        if (EquipPanelController.IsPetOwned(p.id))
                        {
                            if (statusText != null) statusText.text = $"Đã sở hữu {p.petName}.";
                            return;
                        }
                        if (PlayerEconomy.TrySpendGem(price))
                        {
                            EquipPanelController.SetPetOwned(p.id, true);
                            GameSessionConfig.SelectedPetId = p.id;
                            _lobby?.PlaySfxClip(cashClip);
                            _lobby?.RefreshAll();
                            RefreshView();
                        }
                    });
                });
            }
        }

        private void PopulateGadgetCards()
        {
            var gadgets = GadgetManager.GetAllGadgets();
            if (gadgets.Count == 0) return;
            int count = Mathf.Min(gadgets.Count, 12);
            int offset = (_shopRotationSeed * 3) % gadgets.Count;
            for (int i = 0; i < count; i++)
            {
                var g = gadgets[(i + offset) % gadgets.Count];
                Sprite ico = (gadgetIconSprites != null && g.id - 1 >= 0 && g.id - 1 < gadgetIconSprites.Length) ? gadgetIconSprites[g.id - 1] : null;
                int price = 15000 + g.rank * 5000;
                CreateShopItemCard(g.name, ico, g.rank, GadgetManager.GetGadgetLevel(g.id), price, true, false, () =>
                {
                    OpenTradeModal(false, g.id, g.name, $"Phụ kiện hạng {g.rank} (+{g.hp} HP, +{g.atk} ATK).", ico, price, true, 1, qty =>
                    {
                        int targetSlot = -1;
                        for (int s = 0; s < 6; s++)
                        {
                            if (GadgetManager.IsSlotUnlocked(s) && GadgetManager.GetEquippedGadgetId(s) == 0)
                            {
                                targetSlot = s;
                                break;
                            }
                        }
                        if (targetSlot < 0)
                        {
                            if (statusText != null) statusText.text = "Đã đầy 6 ô phụ kiện.";
                            return;
                        }
                        if (PlayerEconomy.TrySpendGold(price))
                        {
                            GadgetManager.EquipGadget(targetSlot, g.id);
                            _lobby?.PlaySfxClip(cashClip);
                            _lobby?.RefreshAll();
                            RefreshView();
                        }
                    });
                });
            }
        }

        private void ShowShopFeedback(string msg)
        {
            if (statusText != null) statusText.text = msg;
            else if (bottomRefreshLabel != null) bottomRefreshLabel.text = msg;
        }

        private void PopulateSellCards()
        {
            int shown = 0;

            // Authentic APK thanhly.json: reward types 8 (Material), 9 (Fruit), 10 (PetFrag), 11 (CosmeticFrag)
            // 1. Materials (rewardType = 8, IDs 1..25)
            for (int matId = 1; matId <= 25; matId++)
            {
                int owned = PlayerPrefs.GetInt($"BoomBa_MatQty_{matId}", 0);
                if (owned <= 0) continue;
                int rank = ((matId - 1) % 5) + 1;
                int sellGold = LookupSellGold(8, rank);
                if (sellGold <= 0) continue;
                shown++;
                int capId = matId;
                string capName = $"Nguyên liệu #{matId} (Bậc {rank})";
                CreateShopItemCard(capName, null, rank, owned, sellGold, true, true, () =>
                {
                    int curOwned = PlayerPrefs.GetInt($"BoomBa_MatQty_{capId}", 0);
                    if (curOwned <= 0) return;
                    OpenTradeModal(true, capId, capName, $"Thanh lý {capName} nhận {sellGold:N0} Gold mỗi món.", null, sellGold, true, curOwned, qty =>
                    {
                        PlayerPrefs.SetInt($"BoomBa_MatQty_{capId}", Mathf.Max(0, curOwned - qty));
                        PlayerPrefs.Save();
                        PlayerEconomy.AddGold(sellGold * qty);
                        _lobby?.PlaySfxClip(cashClip);
                        _lobby?.RefreshAll();
                        RefreshView();
                    });
                });
            }

            // 2. Pet Fruits (rewardType = 9, IDs 1..47)
            for (int fruitId = 1; fruitId <= 47; fruitId++)
            {
                int owned = PetFoodPanelController.GetFruitQty(fruitId);
                if (owned <= 0) continue;
                int rank = Mathf.Clamp(((fruitId - 1) / 10) + 1, 1, 5);
                int sellGold = LookupSellGold(9, rank);
                if (sellGold <= 0) continue;
                shown++;
                int capId = fruitId;
                string capName = PetFoodPanelController.GetFruitName(fruitId);
                CreateShopItemCard(capName, null, rank, owned, sellGold, true, true, () =>
                {
                    int curOwned = PetFoodPanelController.GetFruitQty(capId);
                    if (curOwned <= 0) return;
                    OpenTradeModal(true, capId, capName, $"Thanh lý {capName} nhận {sellGold:N0} Gold mỗi món.", null, sellGold, true, curOwned, qty =>
                    {
                        PlayerPrefs.SetInt($"BoomBa_FruitQty_{capId}", Mathf.Max(0, curOwned - qty));
                        PlayerPrefs.Save();
                        PlayerEconomy.AddGold(sellGold * qty);
                        _lobby?.PlaySfxClip(cashClip);
                        _lobby?.RefreshAll();
                        RefreshView();
                    });
                });
            }

            if (shown == 0)
                ShowShopFeedback("Túi đồ trống — Chưa có vật phẩm thanh lý.");
        }

        private void CreateShopItemCard(string itemName, Sprite icon, int rank, int badgeVal, int price, bool isGold, bool isSell, Action onClick)
        {
            // Exact YAML ShopItem: 350x150, bgr_content_15.png (Sliced)
            var go = new GameObject($"ShopItem_{itemName}");
            go.transform.SetParent(gridContentRoot, false);
            var img = go.AddComponent<Image>();
            img.sprite = shopItemBgSprite;
            img.type = Image.Type.Sliced;
            img.color = shopItemBgSprite != null ? new Color(1f, 0.97f, 0.90f, 1f) : new Color(0.95f, 0.89f, 0.78f, 1f);
            var cardOutline = go.AddComponent<Outline>();
            cardOutline.effectColor = new Color(0.55f, 0.34f, 0.14f, 0.92f);
            cardOutline.effectDistance = new Vector2(2f, -2f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => { _lobby?.PlayClick(); onClick?.Invoke(); });

            // Left ItemReward (100x100, anchor=(0,0.5), pos=(10,0))
            var itemBox = new GameObject("ItemReward");
            itemBox.transform.SetParent(go.transform, false);
            var ibRt = itemBox.AddComponent<RectTransform>();
            ibRt.anchorMin = ibRt.anchorMax = new Vector2(0f, 0.5f);
            ibRt.pivot = new Vector2(0f, 0.5f);
            ibRt.anchoredPosition = new Vector2(12f, 0f);
            ibRt.sizeDelta = new Vector2(100f, 100f);

            Sprite border = (rankBorderSprites != null && rankBorderSprites.Length > 0)
                ? rankBorderSprites[Mathf.Clamp(rank - 1, 0, rankBorderSprites.Length - 1)] : null;
            var bImg = itemBox.AddComponent<Image>();
            bImg.sprite = border;
            bImg.color = border != null ? Color.white : new Color(0.86f, 0.76f, 0.60f, 1f);
            bImg.preserveAspect = true;
            bImg.raycastTarget = false;
            var boxOutline = itemBox.AddComponent<Outline>();
            boxOutline.effectColor = new Color(0.48f, 0.28f, 0.12f, 0.9f);
            boxOutline.effectDistance = new Vector2(1.5f, -1.5f);

            CreateImg("Icon", itemBox.transform, icon != null ? icon : goldIconSprite, Vector2.zero, new Vector2(78f, 78f), true);

            if (badgeVal > 0)
            {
                var lvl = CreateImg("Level", itemBox.transform, levelBadgeSprite, Vector2.zero, new Vector2(44f, 44f), true);
                lvl.rectTransform.anchorMin = lvl.rectTransform.anchorMax = new Vector2(1f, 0f);
                lvl.rectTransform.anchoredPosition = new Vector2(-8f, 10f);
                CreateTxt("Val", lvl.transform, badgeVal.ToString(), Vector2.zero, new Vector2(38f, 26f), 17, Color.white, TextAnchor.MiddleCenter, true);
            }

            // Right vGroup: Name + Buy/Sell Price pill (bgr_label_1.png)
            CreateTxt("Name", go.transform, itemName, new Vector2(56f, 34f), new Vector2(215f, 32f), 20, Color.white, TextAnchor.MiddleLeft, true);
            CreateTxt("ActionHint", go.transform, isSell ? "Bán:" : "Mua:", new Vector2(-22f, -24f), new Vector2(60f, 28f), 17, Color.white, TextAnchor.MiddleLeft, true);

            var priceBox = CreateImg("PricePill", go.transform, priceLabelSprite, new Vector2(82f, -24f), new Vector2(152f, 44f), false);
            priceBox.type = Image.Type.Sliced;
            CreateImg("PriceType", priceBox.transform, isGold ? goldIconSprite : gemIconSprite, new Vector2(-56f, 0f), new Vector2(36f, 36f), true);
            CreateTxt("Cost", priceBox.transform, price.ToString("N0"), new Vector2(14f, 0f), new Vector2(106f, 30f), 20, new Color(0.33f, 0.26f, 0.19f, 1f), TextAnchor.MiddleCenter, false);
        }

        public void OpenTradeModal(bool isSell, int id, string title, string desc, Sprite icon, int unitPrice, bool isGold, int maxQty, Action<int> onConfirm)
        {
            if (tradeModalRoot == null) { onConfirm?.Invoke(1); return; }
            _modalIsSell = isSell;
            _modalItemId = id;
            _modalItemName = title;
            _modalUnitPrice = unitPrice;
            _modalIsGold = isGold;
            _modalQty = 1;
            _modalMaxQty = Mathf.Max(1, maxQty);
            _modalIcon = icon;
            _modalOnConfirm = onConfirm;

            if (modalTitleText != null) modalTitleText.text = title;
            if (modalDescText != null) modalDescText.text = desc;
            if (modalItemIcon != null) { modalItemIcon.sprite = icon; modalItemIcon.preserveAspect = true; }
            if (modalCurrencyIcon != null) { modalCurrencyIcon.sprite = isGold ? goldIconSprite : gemIconSprite; modalCurrencyIcon.preserveAspect = true; }
            if (modalConfirmLabel != null) modalConfirmLabel.text = isSell ? "Bán" : "Mua";
            RefreshModalNumbers();
            tradeModalRoot.SetActive(true);
            tradeModalRoot.transform.SetAsLastSibling();
        }

        private void AdjustModalQty(int delta)
        {
            _lobby?.PlayClick();
            _modalQty = Mathf.Clamp(_modalQty + delta, 1, _modalMaxQty);
            RefreshModalNumbers();
        }

        private void RefreshModalNumbers()
        {
            if (modalQtyText != null) modalQtyText.text = _modalQty.ToString();
            if (modalTotalCostText != null) modalTotalCostText.text = (_modalUnitPrice * _modalQty).ToString("N0");
        }

        public void ConfirmTradeModal()
        {
            _lobby?.PlayClick();
            var cb = _modalOnConfirm;
            int qty = _modalQty;
            if (tradeModalRoot != null) tradeModalRoot.SetActive(false);
            cb?.Invoke(qty);
        }

        private Dictionary<string, Sprite> _consumeIconMap;

        public Sprite GetConsumeSprite(int id)
        {
            if (consumeIconSprites == null || consumeIconSprites.Length == 0) return goldIconSprite;
            if (_consumeIconMap == null || _consumeIconMap.Count == 0)
            {
                _consumeIconMap = new Dictionary<string, Sprite>(StringComparer.Ordinal);
                for (int i = 0; i < consumeIconSprites.Length; i++)
                {
                    var sp = consumeIconSprites[i];
                    if (sp != null && !string.IsNullOrEmpty(sp.name))
                        _consumeIconMap[sp.name] = sp;
                }
            }

            if (_consumeIconMap.TryGetValue($"consume_{id}", out var exact) && exact != null)
                return exact;

            int idx = Mathf.Clamp(id - 1, 0, consumeIconSprites.Length - 1);
            return consumeIconSprites[idx] != null ? consumeIconSprites[idx] : consumeIconSprites[0];
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, bool preserveAspect)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp; img.preserveAspect = preserveAspect; img.raycastTarget = false;
            return img;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align, bool outline)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.alignment = align; t.color = color;
            t.raycastTarget = false;
            if (outline) { var o = go.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(1.4f, -1.4f); }
            return t;
        }
    }
}
