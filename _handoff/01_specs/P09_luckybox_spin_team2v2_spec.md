# Spec Kỹ Thuật P09 — Rương May Mắn (`LuckyBox`), Vòng Quay (`LuckySpin`) & Đấu Đội 2v2

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Rương May Mắn (`PopupLuckyBox.cs`)
- Hằng số loại rương: `TYPE_CHEST_GOLD = 0` (`:10`), `TYPE_CHEST_GEM = 1` (`:12`).
- `SpinClick(int id)` (`:94-150`): `0` = Rương Vàng x1, `1` = Rương Vàng x10, `2` = Rương Kim Cương x1, `3` = Rương Kim Cương x10.
- Miễn phí theo cooldown (`Update()`, `:54-92`): hiển thị `"hh/mm/ss"`; khi về `<= 0` đổi nhãn thành `Mienphi` và bật chấm đỏ thông báo.
- **Giá mở rương, cooldown gốc & bảng tỉ lệ rơi:** **`UNKNOWN`** trong C# client (server gửi qua Event `113` / `114`).

---

## 2. Vòng Quay May Mắn (`PopupLuckySpin.cs`)
- Chi phí quay mặc định: `m_FeeGem = 10L` (`:54`).
- Số ô quay: **`UNKNOWN`** trong C# (mảng `LuckyItem[]` gán trên Prefab).
- **Công thức vật lý góc quay (`rotatePrepare` `:73-82`, `FixedUpdate` `:241-285`):**
  - Gia tốc tăng tốc: `m_Accel = 15f` rad/s².
  - Vận tốc góc tối đa: `m_SpeedMax = Mathf.PI * 8f` (`≈ 25.1327 rad/s`).
  - Tổng góc giảm tốc: `num = 360f - z`, `num2 = 1800f + (360f - targetAngleZ) + 14.4f`, `totalDeg = num + num2` (5 vòng + `14.4°` offset).
  - Gia tốc giảm tốc: `m_Decel = -Mathf.Pow(m_Speed, 2f) / (2f * totalDeg * (Mathf.PI / 180f))`.
  - Khóa nút đóng popup khi đang quay (`!m_Done || m_WaitAnim`, `:109-121`).

---

## 3. Đấu Đội 2v2 (`PanelRoomTeam.cs`, `PanelRoom.cs`, `RoomModel.cs`)
- Mã chế độ: `RoomModel.TEAM = 1` (`RoomModel.cs:9`), `RoomModel.TRAIN = 3` (`RoomModel.cs:13`).
- Phòng lập đội có `SlotClick(0)` (chủ phòng, nút `Batdau`) và `SlotClick(1)` (đồng đội, nút `"SẴN SÀNG"`) (`PanelRoomTeam.cs:105-122`).
- Thành viên tự động gửi `teamReady()` sau mỗi `1f` giây nếu chưa sẵn sàng (`PanelRoom.cs:40-43, 326-337`).
- Đồng đội gom chung trong `idUserMyTeam` (`PanelRoom.cs:66-69`). *(Logic chia cặp 2v2 / matchmaking thực tế chạy trên server → `UNKNOWN`.)*

---

## 4. Asset UI, Spine VFX (`3.4.02`) & SFX đã kiểm chứng
- **UI có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:** `luckybox/` (4 PNG), `luckyspin/` (16 PNG).
- **Spine VFX (`3.4.02`):**
  - `spine/effect/effect_open_gift/item_showing.{json,atlas.atlas,png}` (anim: `Start`)
  - `spine/effect/focus/Focus_ring.{json,atlas.atlas,png}` (anim: `Focus`)
- **SFX có sẵn trong `BoomBa/Assets/BoomBaAssets/Sounds/`:** `open_chest.ogg`, `sm_spinning.ogg`, `sm_result.ogg`, `GetGold.ogg`, `cuuthuong.ogg`.
