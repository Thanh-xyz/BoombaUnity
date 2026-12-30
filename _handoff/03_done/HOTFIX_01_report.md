# Báo cáo hoàn thành HOTFIX_01 — Sửa Mapping Nhân Vật Spine (`avatarId`) & Lỗi Đồ Hoạ UI (`LobbyScene` + `BattleHUD`)

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D, Spine `3.4` Runtime)
- **Trạng thái Unity Console:** **0 errors**

## 1. Sửa BUG #1 — Ánh xạ ĐÚNG 7 Hero Spine theo `avatarId` thật
Copy sạch `pack/spine/hero/{11,21,31,41,51,84}/` vào `Assets/BoomBaAssets/Spine/hero/` (chuyển `"spine":"3.4.02"` cho `Player51`, và `"spine":"3.4.02"` + `"deform"` → `"ffd"` cho `Player84`), sinh đủ Material URP 2D (`Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false`), `AtlasAsset` và `SkeletonDataAsset`:
- `Hero_1.asset` (**Sún Ngơ**) → `Player1_SkeletonData` (`OK`)
- `Hero_2.asset` (**Trẩu Tre**) → `Player11_SkeletonData` (`OK`) + cập nhật `Bot_TrauTre.prefab` & `BattleScene`
- `Hero_3.asset` (**Mốc Xoăn**) → `Player21_SkeletonData` (`OK`)
- `Hero_4.asset` (**Phệ Dô**) → `Player31_SkeletonData` (`OK`)
- `Hero_5.asset` (**Tí Lùn**) → `Player41_SkeletonData` (`OK`)
- `Hero_6.asset` (**Tiên cá**) → `Player51_SkeletonData` (`OK`)
- `Hero_7.asset` (**Sóc**) → `Player84_SkeletonData` (`OK`)

## 2. Sửa BUG #2 — Đồ Hoạ & Bố Cục UI (`LobbyScene` + `BattleHUD`)
- **9-Slice `bgr_item_lable.png`:** đặt `spriteBorder = (16, 16, 16, 16)` sạch.
- **`LobbyScene.unity`:**
  - Thay `TopInfoBar` bằng `bgr_item_lable.png` (`Image.Type.Sliced`, `#102438E8`, `1240×86`) — loại bỏ hoàn toàn chữ `"Thông Tin"` kéo giãn.
  - Đưa cụm preview Hero / Pet / Bomb sang bên trái (`Hero: (-4.0, -1.5, scale 2.3)`, `Pet: (-5.5, -1.5, scale 1.6)`, `Bomb: (-2.7, -1.45, scale 1.85)`) đứng trên bệ `bgr_char.png` đúng tỷ lệ dọc — không bao giờ bị popup che.
  - Đặt toàn bộ 5 panel bên phải (`EquipPanel`, `MapSelectPanel`, `UpgradePanel`, `DailyRewardPanel`, `CampaignPanel`) tại `(240, -30)`, kích thước `(740, 520)`, nền `bgr_item_lable.png` (`Sliced`, `#14263AEF`) và `SetAsLastSibling()` để luôn nổi trên nút Sảnh.
  - Thay ô slot `Rounded.png` sọc vàng trong `EquipPanel` & `DailyRewardPanel` bằng `bgr_item_lable.png` (`Sliced`, `#1E354DF0`), `preserveAspect = true` trên icon, chữ tên **trắng đậm + Outline đen** nổi bật rõ nét.
- **`BattleHUD` (`BattleScene.unity`):**
  - Gắn `playerPortraitImage` (`PlayerPortrait`) và `botPortraitImage` (`BotPortrait`) đúng vào `characterData.portraitSprite` (`preserveAspect = true`) và tự cập nhật khi đổi Hero.
  - Gắn `skillLabelText` (`SkillKeyLabel`) tự cập nhật động `$"Z - {data.skillName}"` (VD: `"Z - Cuồng bạo"`, `"Z - Bật nhảy"`, ...).
- Tạo Editor Tool: `Assets/_Project/Editor/Hotfix01FixTool.cs` (`BoomBa/HOTFIX_01/Apply Hero Mapping & UI Fixes`).

## 3. Ảnh chụp kiểm chứng & Console
- `Assets/Screenshots/hotfix01_lobby_fixed.png`: Xác nhận `TopInfoBar` sạch, `Tí Lùn` (`Player41`) đứng rõ bên trái trên bệ dọc không bị che, 7 ô Hero sắc nét + chữ trắng đậm rõ.
- `Assets/Screenshots/hotfix01_battle_fixed.png`: Xác nhận 2 khung avatar góc trên hiển thị chân dung thật (không trắng trơn), `Mốc Xoăn` (`Player21`) & `Trẩu Tre` (`Player11`) khớp 100% chân dung, nút skill hiển thị đúng `"Z - Cuồng bạo"`.
- **Unity Console:** `0 errors`.
