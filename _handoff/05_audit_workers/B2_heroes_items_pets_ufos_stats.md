# Audit Report B2 (heroes_items_pets_ufos_stats)
- Worker: `worker15/gpt-6.3-astra` | Exit: `0` | Duration: `379.0s` | ToolCalls: `6` | Retries: `2` | Tokens: `in=57931, out=2887`

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Parity: 88%** cho phạm vi B2. Đây là ước lượng theo audit tĩnh các file và luồng chỉ số đã kiểm tra, không phải kết quả chạy thử trong Unity.

- **DB:** Cả 7 DB hiện tại (`character.txt`, `item_consume.txt`, `pet.txt`, `Ufo.txt`, `set_avatar.txt`, `Symbol.txt`, `stone.txt`) giống byte-for-byte với DB MetaBomb 2.6.3. DB hiện có **11 Pet, 5 UFO, 69 vật phẩm tiêu hao**.
- **Nội dung Pet:** `PetSkillController.cs` có nhánh kỹ năng cho Pet ID `1..11`; `PetFollower.cs` xử lý phân loại hiển thị mount/follower. Các mốc nội tại Lv.15/Lv.30 có triển khai trong `UnitStats.cs`.
- **Kỹ năng Hero:** Đã thấy nhánh 7 Hero trong `HeroSkillController.cs`; ví dụ Sún Ngơ hồi máu theo 50% MaxHP bản thân cho đồng đội cùng team, cooldown 60s (`HeroSkillController.cs:101-113`).
- **11 vật phẩm trận đấu:** Controller lấy item theo slot từ `UfoManager` và có xử lý các hiệu ứng như shield, RevealStealth, Radar (`BattleConsumableController.cs:59-63, 175-216`).
- **Cộng chỉ số:** Trận đấu có cộng Pet, phụ kiện, cosmetic và UFO vào HP/ATK (`UnitStats.cs:171-187`); cosmetic manager tính Skin, Symbol và 3 ô đá (`CosmeticBonusManager.cs:165-202`).

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI

- **[P1] Chỉ số ATK của Bom không được cộng vào ATK trong trận** | Mảng: `Logic`
  - **Game gốc:** `.../Assembly-CSharp/UserCharacterModel.cs:65-72` cộng `addAtkBomb` vào `TotalAddAtk`; `:110-116` lấy ATK từ `BombModel.getTotalAtk()` khi xử lý `PlayerAvatar.BOMB_ID`.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Player/UnitStats.cs:169-187` tính `bonusAtk` từ Gadget, Cosmetic, UFO và Pet, rồi gán `BaseAttackPower`; đoạn này không đọc Bomb đã chọn và không cộng ATK của Bom. Trong khi đó `LobbySceneController.cs:831` có cộng `bombDb.GetTotalAtk(bombLv)` ở phần tổng chỉ số Sảnh.
  - **Cách sửa chuẩn gốc:** Đưa ATK của Bom đang trang bị và cấp Bom vào phép tính `BaseAttackPower` trong `UnitStats.InitFromData()`, đồng bộ với cách tính tổng ATK ở Sảnh.

- **[P1] Chỉ số cộng thêm từ Pet bị thiếu trong trận: các chỉ số bom/tầm nổ/tốc độ** | Mảng: `Logic`
  - **Game gốc:** `.../Assembly-CSharp/UserCharacterModel.cs:132-147` lấy Pet đang trang bị và cộng `addBoomMin`, `addBoomMax`, `addSpeedMin`, `addSpeedMax`, `addLengthMin`, `addLengthMax` từ Pet theo cấp.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Player/UnitStats.cs:176-194` chỉ cộng HP/ATK từ Pet; `MaxBombs`, `BombRange`, `speedLv` khởi tạo từ dữ liệu Hero ở `:188-194`. Phần passives ở `:196-249` điều chỉnh theo Pet ID/mốc cấp, nhưng không cộng các chỉ số Pet theo cấp như công thức gốc.
  - **Cách sửa chuẩn gốc:** Lấy các điểm cộng theo cấp của Pet đang chọn và cộng vào bomb min/max, speed min/max, length min/max trước khi áp cap và chuyển speed level sang đơn vị di chuyển.

### Ghi chú phạm vi audit

Không ghi nhận sai lệch DB trong 7 file được yêu cầu. Kiểm tra này cũng chưa xác nhận đầy đủ từng giá trị/điều kiện của mọi kỹ năng, item, passive và ngũ hành bằng đối chiếu toàn bộ công thức gốc với runtime hiện tại; vì vậy không kết luận chúng đạt parity tuyệt đối chỉ dựa trên tên nhánh hoặc ghi chú handoff.

## 3. Asset gốc cần trích xuất thêm

**Chưa thấy asset cần trích xuất thêm trong phạm vi B2.** DB nguồn và DB BoomBa hiện tại trùng khớp; handoff cũng ghi nhận đã nhập roster Pet/UFO và các Spine liên quan.
