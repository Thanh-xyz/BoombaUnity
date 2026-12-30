# UI_07 (MÀN 7: HỘP THƯ, CÀI ĐẶT, GIFTCODE & XẾP HẠNG) — Dựng `MailPopup`, `PopupSetting`, `PopupGiftCode`, `RankTop` & `PopupRankDetail` Chuẩn Tọa Độ YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` — tỉ lệ gốc `1136×640`, scale mượt lên `1280×720`):**
> - `Resources/prefabs/common/MailPopup.prefab`
> - `Resources/prefabs/common/PopupSetting.prefab`
> - `Resources/prefabs/common/PopupGiftCode.prefab`
> - `Resources/prefabs/homescene/RankTop.prefab` & `Resources/prefabs/rank/PopupRankDetail.prefab`
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & dựng UI mới trong C# Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng 100% Có Sẵn + 1 PNG Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Hộp thư (`Mail`): `common/background/{bgr_round_1,bgr_content_1,bgr_content_2}.png`, `mail/line.png`, `common/button/{btn_close_1,btn_type1_1}.png`.
  - Cài đặt (`Setting`): `common/background/bgr_content_10.png`, `common/other/Ellipse.png`, `common/button/btn_type1_3.png`, `setting/{title,nen_on,hieu_ung_on,dp_on,joy_on,bgr_round,Shape-5-copy-2}.png` (và các bản `*_off.png` nếu có).
  - Giftcode: `common/background/bgr_content_13.png`.
  - Xếp hạng (`RankTop` / `PopupRankDetail`): `common/background/{bgr_round_7,bgr_content_22}.png`, `equipscene/info_symbol.png`, `common/titlerankname/Rank_Title.png`.
- **Copy thêm PNG sạch từ `MetaBomb_Exported` (nếu chưa có trong `BoomBa/Assets/BoomBaAssets/UI_Original/`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_ui.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_ui.png`

---

## 2. Bảng Tọa Độ YAML Gốc — `MailPopup` (`1080×570`, Hộp Thư Chia 2 Cột)
- `BgrPopup`: `#000000` (`a=0.55`).
- `Bgr`: `size=(1080, 570)`, `bgr_round_1.png` (`Sliced`) → `bgr_content` (`pos=(0, -20)`, `size=(-40, -40)`, `bgr_content_1.png`).
- `Close_Btn`: `anchor=(1, 1)`, `pos=(-8, -3)`, `size=(64, 66)`, `btn_close_1.png`.
- Đường phân cách dọc `line`: `anchor=(0.5, 1)`, `pos=(-288, -285)`, `size=(3, 480)`, sprite = `mail/line.png`.
- **Cột Trái `ScrollRect_Inbox`:** `anchor=(0.5, 1)`, `pos=(-387, -271)`, `size=(225, 489.2)` — danh sách thư từ `MailManager` (`P16`); khi rỗng hiện `Empty_Notify` (`"Hộp thư trống."`, `24pt`, `#323232`).
- **Cột Phải `PanelContent`:**
  - Nền `Bgr`: `pos=(120, 0)`, `size=(750, 483)`, `bgr_content_2.png` (`a=0.39`).
  - `TitleLayout` (`pos=(119.5, -275.5)`, `size=(750, 60)`): `"Tiêu đề:"` (`24pt`, `#646464`) + `Value_Title` (`24pt` trắng).
  - `ScrollView_Content` (`pos=(120, -381)`, `size=(670, 227)`, `bgr_content_2.png` `a=0.39`): `Value_Content` (`24pt`, `#000000`).
  - `RewardLayout` đáy (`anchor=(0.5, 0)`, `pos=(119.5, 282)`, `size=(750, 135)`): dải cuộn quà `533×130` bên trái + nút **`Nhận` (`Receive`)** bên phải (`pos=(285, 0)`, `size=(136, 66)`, `btn_type1_1.png`, chữ trắng `24pt`) hoặc nhãn `"Đã nhận"` (`#646464`).

---

## 3. Bảng Tọa Độ YAML Gốc — `PopupSetting` (`813.6×436.9`) & `PopupGiftCode` (`460×333.9`)

### A. `PopupSetting` (Âm Thanh + Điều Khiển 4 Kiểu + Hiện Tên & Thoát)
- `Content`: `size=(813.6, 436.9)`, `bgr_round_1.png` → `bgr` (`-30, -30`, `bgr_content_1.png`).
- **Hộp Trên Trái `PanelSound` (`480×178.5`, `pos=(270, 14)`):** nền `bgr_content_10.png` (`Sliced`), ruy-băng `setting/title.png` (`181×38`, chữ trắng `18pt` `"Âm thanh"`):
  - `Music` (`pos=(84, -99)`): vòng tròn `common/other/Ellipse.png` (`95×94`) + `BtnMusic` (`74×75`, `setting/nen_on.png`) + nhãn `"Nhạc nền"` (`18pt`, `#6C573D`, `pos=(0, -55.6)`).
  - `Effect` (`pos=(263, -99)`): vòng tròn `Ellipse.png` (`95×94`) + `BtnEffect` (`74×75`, `setting/hieu_ung_on.png`) + nhãn `"Hiệu ứng"` (`18pt`, `#6C573D`).
- **Hộp Dưới Trái `PanelControl` (`480×178.5`, `pos=(270, -175)`):** nền `bgr_content_10.png`, ruy-băng `setting/title.png` (`"Điều khiển"`):
  - 4 nút tròn (`Ellipse.png` `95×94` + icon `74×75`, `y=-90.1`): `Dpad` (`x=59`, `dp_on.png`), `Joystick Move` (`x=180`, `joy_on.png`), `Joystick Fixed 1` (`x=295`, `joy_on.png`), `Fixed Joystick 2` (`x=405`, `joy_on.png`), nhãn `#6C573D` `18pt`.
- **Cột Phải `PanelOther` (`256×368.8`, `pos=(257, -7)`):** nền `bgr_content_10.png`:
  - Công tắc `DisplayName` (`pos=(0, 107)`): `"Hiện tên"` (`#6C573D`), thanh trượt `setting/bgr_round.png` (`233×48`) + nút gạt `setting/Shape-5-copy-2.png` (`117×49`, `pos=(-60, 0)` / `(+60, 0)`), chữ trắng `23pt` `"Bật     Tắt"`.
  - Nút **`Tiếp tục` (`ButtonPlay`)**: `pos=(0, -46)`, `size=(208, 53)`, `btn_type1_1.png`, `23pt` trắng.
  - Nút **`Thoát / Đăng xuất` (`ButtonQuit`)**: `pos=(0, -112)`, `size=(208, 53)`, `btn_type1_3.png`, `23pt` trắng.

### B. `PopupGiftCode` (`460×333.9`, Nhập Mã `BOOMBA2026`)
- `Content`: `size=(460, 333.9)`, `bgr_round_1.png` → `Panel` (`pos=(0, -67)`, `size=(-36, -85)`, `bgr_content_1.png`).
- Tiêu đề `"Quà tặng"` (`25pt` trắng, `pos=(0, 155)`).
- Ô nhập `InputField`: `size=(350, 70)`, `bgr_content_13.png` (`Sliced`), placeholder `"Mã quà tặng"` (`20pt`, `#323232`).
- Nút **`Gửi`**: `pos=(0, -102.7)`, `size=(204, 79.2)`, `btn_type1_1.png`, `25pt` trắng (nối `BOOMBA2026` từ `P16`).
- `Close`: `pos=(205, 148)`, `size=(64, 66)`, `btn_close_1.png`.

---

## 4. Bảng Tọa Độ YAML Gốc — `RankTop` (`920×620`) & `PopupRankDetail` (`1080×550`)
- **`RankTop`:**
  - `Panel`: `pos=(60, -5)`, `size=(920, 620)`, `bgr_round_7.png` (`Sliced`).
  - `BigColumn` (Tab ngang đỉnh): `anchor=(0, 1)-(1, 1)`, `pos=(-20, -3)`, `height=70`.
  - `BigRow` (Tab dọc trái): `anchor=(0, 0)-(0, 1)`, `pos=(43.5, 20)`, `width=200`.
  - `Child` (Bảng danh sách): `pos=(0, -27.5)`, `size=(-40, -75)`, `bgr_content_22.png` (`Sliced`):
    - Header `User` (`830×40`): 3 cột `200px / 385px / 245px`, chữ nâu `#573A23` `22pt` (`Hạng | Nhân vật | Cúp`).
    - `Scroll View`: `height=400`, `Viewport` (`mask_ui.png`).
    - Thanh đáy `Me` (`height=100`): hiện hạng của bản thân (`"Bạn"`, `#573A23`) + `"Kết thúc mùa:"` + đồng hồ `#FF0000` + nút `Help` (`equipscene/info_symbol.png` — bấm mở `PopupRankDetail`).
  - `Close`: `anchor=(1, 1)`, `pos=(30.5, 11.5)`, `size=(65, 65)`, `btn_close_1.png`.
- **`PopupRankDetail` (`1080×550`):**
  - `Content`: `bgr_round_1.png` → `Panel` (`pos=(0, -25)`, `size=(-40, -90)`, `bgr_content_1.png`).
  - Tiêu đề `"BẬC XẾP HẠNG"` (`pos=(0, 235.1)`, `32pt`, `#FFCE00`, hoặc `Rank_Title.png` `197×47`).
  - `Close`: `anchor=(1, 1)`, `pos=(0, 64)`, `size=(64, 66)`, `btn_close_1.png`.

---

## 5. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Nối các nút Sảnh: **`Thư`** (Dock trái) → `MailPopup`, **`Cài đặt`** (Dock phải) → `PopupSetting` (kèm nút mở `PopupGiftCode`), **`Xếp hạng`** (Dock trái) → `RankTop` (nút `info_symbol` mở `PopupRankDetail`).
2. `Unity Console = 0 errors`.
3. Chụp 3 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui07_mail_popup.png` (`MailPopup` 2 cột phân cách bởi `mail/line.png` + danh sách thư + nút `Nhận`).
   - `ui07_setting_popup.png` (`PopupSetting` đủ `PanelSound`, `PanelControl` 4 nút tròn `Ellipse`, `PanelOther` công tắc `DisplayName`).
   - `ui07_rank_top.png` (`RankTop` khung `bgr_round_7`, nội dung `bgr_content_22`, 3 cột `#573A23` + thanh `Me` đáy).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_07_report.md` và cập nhật `UI_07` → `DONE` trên `00_BOARD.md`.
