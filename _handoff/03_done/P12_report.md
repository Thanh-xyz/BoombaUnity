# Báo cáo hoàn thành P12 — Chế Độ Zombie, Mở Rộng Skin `Hero 8..17` / `Bom 16..25` & Loading Screen

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D, Spine `3.4` Runtime)
- **Trạng thái Unity Console:** **0 errors**

## 1. Tài nguyên & File đã tạo / cập nhật
- Copy sạch **10 Hero Skin `8..17`** (`3.4.02`, gắn nhãn rõ Skin Sún Ngơ / Trẩu Tre) & **10 Bom `16..25`** (`3.4.02`) + 10 icon Bom, sinh đủ Material URP 2D (`Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false`).
- `Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs`: singleton `DontDestroyOnLoad`, chuyển scene bất đồng bộ `LoadSceneAsync`, hiển thị `loading.png`, thanh tiến độ và tip ngẫu nhiên từ `tip.txt`.
- **Chế độ Zombie Survival (`SelectedMode = 3`):** `UnitStats.InfectAsZombie()` (tint xanh lá, `+20%` tốc độ, `2.5×` HP, tắt `enableRescueState`, `zombie_skill.ogg`), `GameManager.SpawnZombieMode()` (4 nhân vật: 1 Zombie + 3 Survivor, lây nhiễm khi chạm `<= 0.85f`), nút `Zombie` trên `MapSelectPanelController`.
- `Assets/_Project/Editor/P12ZombieSkinsLoadingBuilder.cs` (`BoomBa/P12/Build Zombie Mode, Extra Skins & Loading`).

## 2. Kết quả kiểm thử Play Mode
- **Skin mới:** `Hero 17` (`valid = True`) & `Bom 25` (`valid = True`), không hồng shader.
- **Loading Screen & Zombie Mode:** `SceneLoadingOverlay` chuyển scene bất đồng bộ với thanh tiến độ & tip từ `tip.txt` không lỗi.
- Ảnh chụp xác nhận: `Assets/Screenshots/p12_zombie_skins.png`.
- **Unity Console:** `0 errors`.
