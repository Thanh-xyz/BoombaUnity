# Spec Kỹ Thuật P11 — Nhiệm Vụ Hàng Ngày, Chế Tạo Nguyên Liệu (`Graft`) & Xếp Hạng Cúp (`Rank`)

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Nhiệm Vụ Hàng Ngày (`MissionControl.cs` & `ItemMissionControl.cs`)
- **Tab IDs (`MissionControl.cs:12-16`):** `TYPE_MISSION = 0` (`hangngay`), `TYPE_INVITE_FB = 1`, `TYPE_LOGIN_7 = 2`.
- **Chấm đỏ notify (`MissionControl.cs:135-145`):** `SetStatusNotify(7, numbComplete > 0)`.
- **Trạng thái nhiệm vụ (`ItemMissionControl.cs:8-14, 40-97`):**
  - `NOT_COMPLETE = 0`: hiện `currValue + "/" + requireValue`, nút dùng `btn_type1_2.png`.
  - `COMPLETE = 1` (có tính notify) / `COMPLETE_NOT_NOTIFY = 2`: hiện `Hoanthanh`, nút dùng `btn_type1_1.png`.
  - `RECIEVED = 3`: ẩn nút nhận.
- **Điểm năng động / mốc thưởng năng động:** **`UNKNOWN`** trong `MissionControl.cs`.

---

## 2. Chế Tạo / Ghép Nguyên Liệu (`GraftSceneController.cs` & `material.json`)
- Cấu trúc mỗi slot nguyên liệu (`GraftSceneController.cs:74-99`): `[type, idItem, numbSoulRequire, numOwned]`.
- Bấm ghép (`GraftItemClick`, `:136-143`) → thông báo `ChetaovatphamOk` (`:188-194`).
- **Tỉ lệ ghép thành công / phí vàng:** **`UNKNOWN`** trong client C# (server xử lý qua Event `302`/`303`).
- **`pack/database/material.json`:** nguyên liệu 5 hệ, bậc 1..5 với `point = 5, 10, 15, 20, 25`, `atomic = 1, 5, 25, 125, 625` (ví dụ `Tinh thiết 1..5`, `Tinh Mộc 1..5`, ...).

---

## 3. Xếp Hạng Cúp (`Util.cs:73-80, 353-366` & `pack/database/rank.txt`)
- `getRankName(int rank)` (`Util.cs:73-80`): clamp `rank >= 1`, trả `dataRank[rank].rankName`.
- `createSpriteRank(int rank, bool isSmall)` (`Util.cs:353-366`): clamp `rank >= 1`.
- **Ngưỡng cúp mẫu trong `rank.txt`:**
  - `id=1`: `Chưa xếp hạng` (`0`, win `+25`, lose `-0`)
  - `id=2`: `Đồng 5` (`100`, win `+20`, lose `-5`)
  - `id=3`: `Đồng 4` (`200`, win `+20`, lose `-5`)
  - `id=4`: `Đồng 3` (`300`, win `+20`, lose `-5`)
  - `id=5`: `Đồng 2` (`400`, win `+20`, lose `-5`)
  - `id=6`: `Đồng 1` (`500`, win `+20`, lose `-5`)
  - `id=7`: `Bạc 5` (`800`, win `+18`, lose `-5`)
- **UI có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:** `common/titlerankname/Rank_1..7.png`, `graftscene/{bgr_graft,bgr_hide,bgr_show}.png`, `common/button/btn_type1_{1,2}.png`.
