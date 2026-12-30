# UI_05 (MÀN 5: CHIẾN DỊCH THÁM HIỂM & BOSS THẾ GIỚI) — Dựng `PopupGateBoss`, `ItemMapBoss`, `ItemGate`, `PopupWorldBoss` & `PopupRewardWorldBoss` Chuẩn Tọa Độ YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` — tỉ lệ gốc `1136×640`, scale mượt lên `1280×720`):**
> - `Resources/prefabs/roomscene/PopupGateBoss.prefab`, `ItemMapBoss.prefab`, `ItemGate.prefab`
> - `Resources/prefabs/actionscene/PopupWorldBoss.prefab` & `PopupRewardWorldBoss.prefab`
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & dựng UI mới trong C# Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng 100% Có Sẵn Trong `BoomBa/Assets/BoomBaAssets/UI_Original/` (0 file cần copy thêm!)
- **Chiến dịch Boss (`PopupGateBoss` / `ItemMapBoss` / `ItemGate`):**
  - Khung: `common/background/{bgr_round_1,bgr_content_1,bgr_content_7,bgr_content_12}.png`, `common/bgr-popup.png`.
  - Nút & Sao: `common/button/{btn_close_1,btn_type1_1,btn_type3_2}.png`, `loginscene/btn_2.png`, `roomscene/{btn_canquet,btn_canquetx10,the_canquet,star,star_0,star_1}.png`, `common/icon/energy.png`.
  - 7 đảo 3D `map_boss.png` & 5 Boss Spine `3.4.02` đã có sẵn từ `P08` và `P18`.
- **Boss Thế Giới (`PopupWorldBoss` / `PopupRewardWorldBoss`):**
  - Khung tối tím-xanh đặc trưng: `common/background/{bgr_round_7,bgr_content_6,bgr_content_10,bgr_content_21}.png`, `common/other/bgr_lable.png`, `roomscene/bgr_chat.png`.
  - Tiêu đề & Nút: `actionscene/{title_boss_Eng,title_phanthuong,lable_lock,icon_info_gift}.png`, `common/button/{btn_close_1,btn_type1_3,Add_btn_2}.png`.

---

## 2. Bảng Tọa Độ YAML Gốc — `PopupGateBoss`, `ItemMapBoss` & `ItemGate` (Chiến Dịch 15 Ải & 7 Đảo Boss)

### A. Thẻ Đảo Boss `ItemMapBoss` (trên Bản đồ Thám Hiểm)
- `ItemMapBoss`: `size=(338, 366)`, `Content` `300×324`, ảnh đảo `bar` (`pos=(0, -4)`, `size=(338, 378)`).
- `bossAvatar`: `pos=(0, -44)`, `scale=(0.90, 0.90)` — gắn **Spine `SkeletonGraphic`** của Boss khu vực đó (`pmaVertexColors = false`).
- Huy hiệu khóa/sao `lock`: `pos=(-109.9, -78)`, `size=(111, 111)`, sprite = `roomscene/star.png`, số sao yêu cầu (`18pt`, `#FFFFFF`, `pos=(0, -28.9)`).

### B. Popup Chi Tiết Ải `PopupGateBoss` (`1025×590`)
- `BgrPopup`: `#000000` (`a=0.47`).
- `BgrListGate`: `size=(1025, 590)`, `bgr_round_1.png` (`Sliced`) → `bgrContent` (`-50, -50`, `bgr_content_1.png`).
- `Button_Close`: `anchor=(1, 1)`, `pos=(-14.5, -22.6)`, `size=(64, 66)`, `btn_close_1.png`.
- **Cột Trái — Danh sách ải `ScrollView`:** `pos=(-260, 0)`, `size=(420, 500)`, nền `bgr_content_12.png` (`Sliced`).
  - Mỗi hàng là **`ItemGate`** (`408×80`, `common/button/btn_type3_2.png` `Sliced`):
    - Tên ải `name`: `anchor=(0, 0.5)`, `pos=(10, 0)`, `size=(215, 30)`, `24pt`, màu nâu `#40362E`.
    - **3 Sao đánh giá (`54×58`):** `Star1` (`pos=(48, 4)`), `Star2` (`pos=(105, 4)`), `Star3` (`pos=(162, 4)`) — sao rỗng `roomscene/star_0.png`, sao vàng đạt được `roomscene/star_1.png`.
- **Cột Phải — Chi tiết ải `BgInfo`:** `pos=(203, 0)`, `size=(445.6, 440)`, `common/bgr-popup.png` (`Sliced`):
  - **Khu Đối thủ (`Enermy`):** `pos=(-123, 229)`, nhãn `"Đối thủ:"` (`18pt`, `#484039`), lượt đánh `NumberWar` (`pos=(288, 0)`, `"Đã đánh 0/3 lần"`, `#8F8176`), dải cuộn ngang `ScrollVer` (`pos=(137, -72)`, `size=(511, 122)`, `bgr_content_7.png`).
  - **Khu Phần thưởng (`Reward`):** `pos=(-123, 55)`, nhãn `"Bạn có thể nhận:"` (`18pt`, `#484039`), dải cuộn ngang `ScrollVer` (`pos=(137, -72)`, `size=(511, 122)`, `bgr_content_12.png`).
  - **3 Nút hành động (`PanelAttk`):**
    1. `Button_QuickAttack_X10`: `pos=(-162.9, -141)`, `size=(152, 50)`, `roomscene/btn_canquetx10.png`, `"Quét 10"` (`18pt` trắng, `pos=(20, 0)`).
    2. `Button_QuickAttack`: `pos=(-2.9, -141)`, `size=(152, 50)`, `roomscene/btn_canquet.png`, `"Càn quét"` (`18pt` trắng, `pos=(20, 0)`).
    3. `Button_Attack` (Vào trận): `pos=(175, -139)`, `size=(190, 70)`, `common/button/btn_type1_1.png` (`Sliced`), `"Thám hiểm"` (`24pt` trắng).
    - (Khi hết lượt hiện `Button_Refesh`: `pos=(176, -141)`, `size=(190, 73.3)`, `loginscene/btn_2.png`, `"Làm mới"` `25pt`.)
  - **Thanh đáy chi phí (`y = -222.5`):**
    - Trái `NumberBom` (`pos=(-157, -222.5)`): `"Bom càn quét:"` (`18pt`, `#484039`) + `roomscene/the_canquet.png` (`61×62`, `pos=(110.8, 6.4)`) + số lượng (`20pt`, `#484039`).
    - Phải `Stamina` (`pos=(160, -222.5)`): `"Tốn thể lực:"` (`18pt`, `#484039`) + `common/icon/energy.png` (`40×39`, `pos=(47, 0)`) + số năng lượng (`20pt`, `#484039`).

---

## 3. Bảng Tọa Độ YAML Gốc — `PopupWorldBoss` (`1008×580`) & `PopupRewardWorldBoss` (`673×577`)

### A. `PopupWorldBoss` (Khung Tím-Xanh Đậm `bgr_round_7.png`)
- `BgrPopup`: `#000000` (`a=0.59`).
- `Bgr`: `size=(1008, 580)`, `bgr_round_7.png` (`Sliced`).
- Tiêu đề đỉnh: `Text` (`pos=(0, 241.7)`, `30pt`, màu cam vàng `#FF9C3E`, **`"BOSS THẾ GIỚI"`**).
- `Close`: `anchor=(1, 1)`, `pos=(-16.3, -17.1)`, `size=(65, 67)`, `btn_close_1.png`.
- **Cột Trái (Boss & Lượt đánh, tất cả `anchor=(0.5, 1)`):**
  - `Label_Stt`: `pos=(-347, -42)`, `size=(235, 43)`, `actionscene/lable_lock.png`, hiện số lượt còn lại (`"Lượt: 3/3"`, `16pt` trắng) + nút cộng `AddTimesWar` (`50×50`, `Add_btn_2.png`, `anchor=(1, 0.5)`, `pos=(12, 0)`).
  - Khung chân dung Boss `Icon`: `pos=(-346, -98)`, `size=(246.2, 342)`, viền `bgr_content_6.png` → lõi `bgr_content_10.png` → `ImageBoss` (hoặc Spine Boss Thế Giới) + nút xem thưởng `Info_btn` (`63×65`, `pos=(-65.4, 112.3)`, `actionscene/icon_info_gift.png` — bấm mở `PopupRewardWorldBoss`).
  - Đồng hồ đếm ngược `Time`: `pos=(-346, -448)`, `size=(235, 45)`, `common/other/bgr_lable.png` (`Sliced`), chữ xanh lá **`#32DD4D` `20pt`**.
  - Nút **`Tấn công`**: `pos=(-347, -534)`, `size=(200, 65)`, `common/button/btn_type1_3.png` (`Sliced`), chữ trắng `22pt` → vào trận đua damage 60s (`WorldBossManager` từ `P16`).
- **Cột Phải (`RankAtk` — Bảng Xếp Hạng Sát Thương):** `anchor=(0.5, 1)`, `pos=(145, -84)`, `size=(685, 480.1)`, nền `bgr_content_21.png` (`Sliced`).
  - Tiêu đề góc trên phải: `Text` (`anchor=(1,1)`, `pos=(-18, 37)`, `18pt`, cyan **`#61F9FF`**, `"Xếp hạng sát thương"`).
  - `Viewport/Layout`: danh sách Top sát thương thật từ `WorldBossManager`.

### B. `PopupRewardWorldBoss` (`673×577`, mở từ `Info_btn`)
- `Bgr`: `size=(673, 577)`, `bgr_round_7.png` (`Sliced`), tiêu đề `"PHẦN THƯỞNG"` (`anchor=(0.5,1)`, `pos=(0, -17.3)`, `26pt`, `#FDB700`).
- `RankAtk`: `anchor=(0.5, 1)`, `pos=(0, -69)`, `size=(625, 430.1)`, `bgr_content_21.png` (`Sliced`) — danh sách mốc thưởng Top 1 / Top 2–3 / Top 4–10.
- `Desc` đáy: `anchor=(0.5, 1)`, `pos=(0, -510)`, `size=(626, 50)`, `roomscene/bgr_chat.png` (`Sliced`), chữ cyan `#61F9FF` `18pt`: `"* Phần thưởng sẽ được gửi qua hộp thư sau khi kết thúc sự kiện."`.
- `Close`: `anchor=(1, 1)`, `pos=(-20.1, -18)`, `size=(65, 67)`, `btn_close_1.png`.

---

## 4. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Nối thẻ Spine **`THÁM HIỂM`** trên Sảnh mở Bản đồ 7 đảo `ItemMapBoss` → bấm vào đảo mở `PopupGateBoss` (đủ `ItemGate` 3 sao + `Càn quét / Quét 10 / Thám hiểm` nối với `P08`).
2. Nối nút **`Boss Thế Giới`** (Dock trái Sảnh) mở `PopupWorldBoss` → bấm `icon_info_gift` mở `PopupRewardWorldBoss`, bấm `Tấn công` vào trận Boss Thế Giới (`P16`).
3. `Unity Console = 0 errors`.
4. Chụp 2 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui05_popup_gate_boss.png` (mở `PopupGateBoss` thấy rõ danh sách `ItemGate` 3 sao trái, `Đối thủ`/`Phần thưởng` & 3 nút `Quét 10 / Càn quét / Thám hiểm` phải).
   - `ui05_popup_world_boss.png` (mở `PopupWorldBoss` thấy rõ khung `bgr_round_7`, chân dung Boss trái + đồng hồ `#32DD4D` + `Tấn công`, bảng `Xếp hạng sát thương` cyan `#61F9FF` phải).
5. Viết báo cáo ngắn tại `_handoff/03_done/UI_05_report.md` và cập nhật `UI_05` → `DONE` trên `00_BOARD.md`.
