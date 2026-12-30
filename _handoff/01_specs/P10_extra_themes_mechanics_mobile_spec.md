# Spec Kỹ Thuật P10 — 4 Theme Map Cuối, Địa Hình Đặc Biệt, Đá/Ném Bom & Mobile Touch Joystick

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. 4 Theme Map Cuối (`Util.cs:99-110`)
| Theme (`background`) | Màu nền Camera gốc | File Atlas & Background (`images/map/<theme>/`) | Map JSON mẫu (`BoomBa/Database/map/`) |
|---|---|---|---|
| `Sea` | `#5BCAFEFF` (`:103-106`) | `map_boss_tg3.png`, `bgr.png`, `bgr_1.png`, `bgr_2.png` | `map_1061.json` |
| `Angcovat` | `#60755BFF` (`:99-102`) | `tinh_thach_atlat.png`, `bgr.png`, `bgr_1.png`, `bgr_2.png` | `map_2600.json` |
| `Gold1` | `#334E59FF` (`:107-110`) | `san_vang_atlat.png`, `bgr.png`, `bgr_1.png`, `bgr_2.png` | `map_2700.json` |
| `Gold` | `#334E59FF` (`:107-110`) | `bgr.png`, `bgr_1.png`, `bgr_2.png` *(dùng chung atlas `san_vang_atlat.png`)* | `map_3000.json` |

---

## 2. Địa Hình Đặc Biệt (`Square.cs`, `GameScene.cs`, `GGSorting.cs`)
- `TYPE_GRASS = 8` (`Square.cs:19`), `TYPE_CALTROPS = 9` (`Square.cs:21`), `TYPE_PITS = 15` (`Square.cs:23`).
- `walkAbles()` (`Square.cs:53-56`) và `explosiveAble()` (`Square.cs:148-151`) đều cho phép đi qua và truyền tia nổ trên 3 loại ô này.
- Prefix prefab: `Grass_` / `Caltrops_` / `Pits_` (`GameScene.cs:659-694`).
- Công thức sắp lớp `GGSorting.sorting()` (`GGSorting.cs:27-34`): `1000 - (int)(y * 100f) + height + sortLayer[i]`.
- **Chi tiết sát thương/làm chậm của `Caltrops`/`Pits` và sorting layer cụ thể của bụi cỏ:** **`UNKNOWN`** trong C# client (định nghĩa default offline trong prompt `P10`).

---

## 3. Đá / Trượt Bom & Ném Bom (`BombUI.cs`, `GameScene.cs`)
> *Ghi chú:* File `BombControl.cs` **không tồn tại** trong APK 2018; script thật là **`BombUI.cs`**.

- **Trượt bom thẳng (`BombUI.cs:22, 71-83, 111-123`):** `speed = 12f`, dịch chuyển bằng `Vector3.MoveTowards`, snap khi cách đích `<= 0.1f`.
- **Ném / nhảy bom (`GameScene.cs:1528-1565`, `BombUI.cs:135-196`):**
  - Bấm đặt bom khi đang đứng trên ô có bom gửi input key `25` kèm hướng `(dx, dy)`.
  - Quỹ đạo nhảy parabol `height = 0.5f`, thời gian `0.18f` / bước (`BombUI.cs:135-196`).
- **Điều kiện kích hoạt đá bom (item/va chạm):** **`UNKNOWN`** trong `BombUI.cs` (server gửi `ActPlayerMove`).

---

## 4. Item Đặc Biệt & SFX
- `PlayerStatus.SUPER_MEN = 9` (`PlayerStatus.cs:21`, `PlayerController.cs:494, 579`).
- Sprite đã cắt sẵn từ `P03`: `Item_5_Gloves`, `Item_9_PushBomb`, `Item_13_Superman`.
- SFX có sẵn trong `BoomBa/Assets/BoomBaAssets/Sounds/`: `caltrops.ogg`, `ThrowBomb.ogg`, `jumpBomb.ogg`, `dust.ogg`.
