# Nhiệm vụ: Nâng cấp BoomBa (Unity 6000.0.85f2 URP) dùng bộ 314 Spine 3.4 Animation gốc từ MetaBomb_Exported

Bạn đang làm việc trong project Unity **BoomBa** (`6000.0.85f2`, 2D URP) và kết nối Unity MCP.
Chúng ta vừa trích xuất được **100% bộ asset & hoạt ảnh Spine 2D gốc (phiên bản Spine `3.4.02`)** đầy đủ 4 hướng đi, đứng, cưỡi pet, nổ bom, quái vật và VFX!

## 1. Nguồn dữ liệu trên máy
- **Kho Asset + Spine 3.4 đầy đủ (MetaBomb_Exported):**
  `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
  - `pack/spine/hero/` (**117 Hero & Skin** — có đủ 14 animation: `Idle_Down`, `Idle_Right`, `Idle_Top`, `Run_Down`, `Run_Right`, `Run_Top`, `*_Pet`, `Die`)
  - `pack/spine/bomb/` (**69 Bom** — có `Idle`, `Die`)
  - `pack/spine/pet/` (**16 Pet** — có đủ `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die`)
  - `pack/spine/danhhieu/` (**18 Danh hiệu**), `pack/spine/ufo/` (**5 UFO**)
  - `pack/database/` (toàn bộ bảng dữ liệu gốc của game)
  - `pack/hero/`, `pack/bomb/`, `pack/pet/`, `pack/skill/`, `pack/rank/`, `pack/avatar/` (toàn bộ icon gốc)
  - `spine/` (**28 quái vật**, **28 VFX nổ/buff**, **15 UI động**, **5 object gameplay**)
- **Mã nguồn Spine 3.4 Runtime & Logic C# tham khảo (APK Mono 2018):**
  `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
  - Thư mục `Spine/` chứa mã nguồn C# của Spine 3.4 Runtime gốc.

> **LƯU Ý QUAN TRỌNG:**
> - **TUYỆT ĐỐI KHÔNG** copy toàn bộ `Scripts/` cũ từ APK 2018 vào project Unity 6.
> - **TUYỆT ĐỐI KHÔNG** copy file `.meta` cũ từ thư mục trích xuất; chỉ copy file `.png`, `.atlas` (đổi đuôi thành `.atlas.txt` nếu Spine-Unity yêu cầu), `.json`, và `.txt` dữ liệu.
> - Project đang chạy **Unity 6 URP 2D**, nên material của Spine phải dùng shader tương thích URP 2D (như `Universal Render Pipeline/2D/Sprite-Unlit-Default` hoặc `Sprites/Default` có hỗ trợ Alpha/Tint) để **không bị lỗi màu hồng (pink shader)**.

---

## 2. Kế hoạch thực hiện từng bước (Kiểm tra Unity Console = 0 errors sau mỗi bước)

### Bước 1 – Cài đặt Spine 3.4 Runtime sạch cho Unity 6
1. Copy thư mục runtime `Spine/` từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/Spine/` vào `Assets/Plugins/Spine/` (hoặc tải nhánh `3.4`/`3.6` chính chủ từ `EsotericSoftware/spine-runtimes` nếu sạch hơn).
2. Sửa các API deprecated (nếu có) để biên dịch **0 errors** trên Unity `6000.0.85f2` (ví dụ: `FindObjectOfType` → `FindFirstObjectByType`, `Mesh.vertices`, shader `Sprites/Default` cho URP).
3. Gọi `refresh_unity` và kiểm tra **Unity Console = 0 errors**.

### Bước 2 – Import thử 1 bộ mẫu chuẩn (Hero + Pet + Bomb + VFX + Database)
1. Copy vào `Assets/BoomBaAssets/Spine/`:
   - `hero/1/` (`Player1.png`, `Player1.atlas` → `.atlas.txt`, `Player1.json`) + `hero/2/`, `hero/3/` (3 nhân vật mẫu đầu tiên)
   - `pet/1/` (`Pet1.*`) và `pet/2/` (`Pet2.*`)
   - `bomb/1/` (`Boom1.*`) và `bomb/2/` (`Boom2.*`)
   - `effect/explosive/` và `monster/1/` (`01_dinosaur.*`)
   - Toàn bộ `pack/database/` vào `Assets/BoomBaAssets/Database/`
2. Tạo các `AtlasAsset` (gắn Material dùng shader tương thích URP 2D, không bị hồng) và `SkeletonDataAsset` cho `Player1`, `Pet1`, `Boom1`, `01_dinosaur`.
3. Xác nhận `SkeletonDataAsset` load được đủ danh sách animation (`Idle_Down`, `Run_Down`, `Run_Right`, `Run_Top`, `Die`...).

### Bước 3 – Thay thế hoạt ảnh cũ của Nhân vật, Bom & Pet bằng Spine 60 FPS thật
1. Thay thế phần hiển thị tĩnh/cắt mảnh cũ trên Prefab `Player` trong `Assets/_Project/Prefabs/` bằng `SkeletonAnimation` gắn `Player1_SkeletonData`.
2. Viết script `SpineCharacterController.cs` (gắn vào Player & Bot) tự động đổi animation mượt theo hướng di chuyển `Vector2 moveDir`:
   - Đứng yên: `Idle_Down` / `Idle_Right` (flipX nếu hướng trái) / `Idle_Top`.
   - Đang chạy: `Run_Down` / `Run_Right` (flipX nếu đi trái) / `Run_Top`.
   - Khi trúng bom/chết: `Die` (không loop).
   - Giữ nguyên `YSort` (SortingOrder theo `-transform.position.y * 100`) và scale chuẩn vừa khít ô lưới 11×11.
3. Gắn `Pet1` (`SkeletonAnimation`) đi theo sau Player (`PetFollower.cs`) tự đổi `Idle_*` / `Run_*` theo hướng di chuyển.
4. Gắn `Boom1` (`SkeletonAnimation`) cho Prefab Bom chạy `Idle` khi đặt và `Die` khi nổ.

### Bước 4 – Kiểm thử & Báo cáo
1. Lưu Scene & Prefab, kiểm tra **Unity Console = 0 errors**.
2. Chạy thử Play Mode xác nhận:
   - Nhân vật `Player1` chạy 4 hướng (Lên/Xuống/Trái/Phải) bằng hoạt ảnh Spine gốc mượt 60 FPS, không bị hồng shader, không bị ngược mặt.
   - `Pet1` chạy theo sau nhân vật đúng hướng.
   - `Boom1` đặt xuống nhấp nháy đúng animation gốc.
3. Báo cáo kết quả và các bước tiếp theo để mở rộng sang toàn bộ 117 Hero, 69 Bom, 16 Pet và 28 Quái vật.
