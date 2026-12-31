# PROMPT RESEARCH & ĐỐI CHIẾU PHẦN CÒN THIẾU — BOOM BÁ ONLINE (OFFLINE ONLY)

Bạn là **Senior Game Parity Researcher & QA Architect** cho dự án clone **Boom Bá Online** trên Unity 6 (`BoomBa`).

## 1. RÀNG BUỘC BẮT BUỘC (TUYỆT ĐỐI KHÔNG VI PHẠM)
1. **CHỈ RESEARCH & VIẾT BÁO CÁO — KHÔNG SỬA CODE, KHÔNG SỬA SCENE/PREFAB/ASSET:**
   - Hiện tại **KHÔNG có kết nối Unity Editor / Unity MCP**. Không gọi `unityMCP`, không chạy Unity, không chỉnh sửa bất kỳ file `.cs`, `.unity`, `.prefab`, `.asset` nào.
2. **CHỈ PHẠM VI OFFLINE / LOCAL — CHƯA LÀM ONLINE:**
   - Không đề xuất hay rà soát phần networking, multiplayer online, backend server, đăng nhập tài khoản online hay đồng bộ phòng thật.
   - Tập trung 100% vào: **Gameplay offline, cơ chế chiến đấu, nhân vật/pet/bom/item/map, UI/UX, asset/VFX/SFX, vòng lặp kinh tế & tiến trình chơi offline.**
3. **BÁM SÁT GAME GỐC 100% — CẤM BỊA ĐẶT:**
   - Mọi kết luận thiếu/sai **BẮT BUỘC** phải có **2 nguồn bằng chứng song song**:
     1. **Bằng chứng APK gốc** (đường dẫn file + dòng code / key JSON / node YAML prefab / tên PNG hoặc Spine trong `MetaBomb_Exported` hoặc `ExportedUnityProject`).
     2. **Hiện trạng dự án BoomBa** (đường dẫn file + dòng code cụ thể trong `/home/thanh/Documents/1.Projects/BoomBa/`).
   - Tuyệt đối không tự bịa tên tính năng, không tự thêm nút/cơ chế không có trong APK. Nếu một chi tiết chưa tìm thấy trong APK (ví dụ logic nằm trong IL2CPP body bị strip), phải ghi rõ **`UNVERIFIED — cần xác minh thêm`**.

---

## 2. BẢN ĐỒ ĐƯỜNG DẪN CHUẨN (DÙNG ĐÚNG ĐƯỜNG DẪN NÀY)

### Dự án Unity hiện tại (`BoomBa`)
- Thư mục gốc: `/home/thanh/Documents/1.Projects/BoomBa/`
- Source C#: `Assets/_Project/Scripts/` (`Core/`, `Player/`, `Bomb/`, `Battle/`, `Grid/`, `Monster/`, `UI/`, `Data/`)
- EditMode Tests: `Assets/_Project/Editor/Tests/`
- Scenes: `Assets/_Project/Scenes/` (`LoginScene.unity`, `LobbyScene.unity`, `BattleScene.unity`)
- Assets & Database: `Assets/BoomBaAssets/` (`Database/`, `Spine/`, `UI_Original/`, `Sounds/`, `Maps/`) và `Assets/StreamingAssets/`
- Tài liệu tiến độ & lịch sử đã sửa (đọc trước để **không báo trùng** lỗi đã đóng):
  - `/home/thanh/Documents/1.Projects/BoomBa/docs/BUG_TRACKER.md`
  - `/home/thanh/Documents/1.Projects/BoomBa/docs/CHANGELOG.md`
  - `/home/thanh/Documents/1.Projects/BoomBa/docs/WORKER_STATUS.md`

### Nguồn APK gốc (Ground Truth)
- **MetaBomb APK (nguồn chính đầy đủ database + prefab + scene + spine):**
  `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/`
  - Database JSON/txt: `Resources/pack/database/` (`character.txt`, `pet.txt`, `boom.txt`, `map.txt`, `item_consume.txt`, `item_gadget.txt`, `set_avatar.txt`, `symbol.txt`, `ufo.txt`, `rank.txt`, `vip.txt`, ...)
  - Prefabs UI & Gameplay: `Resources/prefabs/` (`equipscene/`, `shopscene/`, `roomscene/`, `game/`, `tooltip/`, `quickmenu/`, ...)
  - Scenes gốc: `Scene/` (`SplashScene.unity`, `GameSelectScene.unity`, `GameScene.unity`, `RoomTeamScene.unity`, `RoomBossScene.unity`, `RoomWarClanScene.unity`, `ArenaScene.unity`, `ClanScene.unity`, `ActionScene.unity`, `LevelScene.unity`)
  - Script headers/fields: `Scripts/Assembly-CSharp/`
  - Textures/Sprites/Spine: `Texture2D/`, `Sprite/`, `Resources/pack/spine/`
- **Boom Bá APK 1.5.0 (đối chiếu chéo):**
  `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/`

---

## 3. PHẦN ĐÃ HOÀN THÀNH (CHỈ KIỂM TRA CHÉO NẾU NGHI REGRESSION, KHÔNG BÁO TRÙNG)
- `BUG-003..037` đã đóng; **50/50 EditMode Tests PASS**.
- 18/18 popup Sảnh đã rà soát UI Visual Play Mode; Sub Menu (`Bottom_0 ↔ Bottom_1`), thẻ `ItemPet` (`evolutionStar: 5`), `CanvasAvatarUI` không cưỡi pet ở Sảnh/Trang bị/Phòng chờ, skill Pet `1, 2, 4, 6, 7, 10`, 69 Bom, 43 Audio `.ogg`, 267 Map JSON đã được xử lý.

---

## 4. QUY TRÌNH RESEARCH BẮT BUỘC (5 BƯỚC)
Thực hiện tuần tự đúng 5 bước sau:
1. **Bước 1 — Đọc nền trạng thái hiện tại:** Đọc `docs/BUG_TRACKER.md` và 60 dòng đầu `docs/CHANGELOG.md` để nắm rõ những gì đã có và đã sửa.
2. **Bước 2 — Lập bản đồ APK gốc trước:** Liệt kê toàn bộ Scenes, Prefabs, Database files và Spine/VFX/Audio của `MetaBomb_Exported` để làm chuẩn đối chiếu.
3. **Bước 3 — Rà soát sâu 6 nhóm trọng tâm còn thiếu/dễ lệch (M1 → M6 bên dưới):** Đối chiếu từng mục giữa APK gốc và code/scene/asset của `BoomBa`.
4. **Bước 4 — Phân loại & chấm điểm hoàn thiện:** Phân mức `P0` (gãy gameplay/blocker), `P1` (sai cơ chế hoặc thiếu tính năng chính so với game gốc), `P2` (lệch UI/VFX/SFX/chỉ số nhỏ), `MISSING_FEATURE` (tính năng offline có trong APK nhưng chưa làm hoặc mới chỉ là stub).
5. **Bước 5 — Xuất báo cáo & chia gói triển khai nhỏ (Handoff Roadmap):** Nhóm các phát hiện thành các gói việc độc lập (mỗi gói 1–3 file, có tiêu chí nghiệm thu rõ ràng) để phiên có Unity thực thi lần lượt.

---

## 5. 6 NHÓM TRỌNG TÂM CẦN RÀ SOÁT SÂU (M1 – M6)

### M1. Chiến đấu (`BattleScene` vs APK `GameScene.unity`)
- **HUD & Điều khiển trong trận:** Đối chiếu `GameScene.unity` với `BattleHUD.cs` & `BattleScene.unity` (bố cục thanh HP/timer/team, nút đặt bom, nút skill Tướng, nút skill Pet, 2 nút vật phẩm Q/E, D-Pad/Joystick, nút Pause/Thoát, thông báo KillFeed/Sudden Death).
- **Kỹ năng còn dấu hỏi (`character.txt` & `pet.txt`):**
  - Hero 2 (`Trẩu Tre`): `duration: 4` trong JSON vs mô tả `3s`.
  - Hero 6 (`Tiên cá`): cơ chế `rối loạn` (chaotic/auto-bomb) và phạm vi vùng ảnh hưởng.
  - Hero 7 (`Sóc — Tốc hành`): `id: 1023`, `value: [35]`, `duration: 5` trong APK thực chất là lướt hay tăng tốc 5s?
  - Pet 7 (`Trâu Chọi`): `"giảm 1 tốc độ"` vs code đang `ApplySlow(0.75f, 4f)`.
- **Cơ chế bóng nước / Cứu đồng đội (`IsBurning`):** Thời gian bị nhốt bóng, đồng đội chạm để cứu, địch chạm để kết liễu ngay (pop bubble), dùng Bình cứu hỏa (18).
- **Địa hình đặc biệt & Bẫy trong 267 `map_*.json`:** Quét toàn bộ tile/item/trap code tồn tại trong 267 file `map_*.json` đối chiếu với `GridManager.cs` xem còn loại ô nào bị bỏ qua hoặc chưa có logic (Băng trượt, Bùn, Cổng dịch chuyển, Công tắc, Bẫy gai, Hố, Gió, Băng chuyền 4 hướng).

### M2. Màn hình Đăng nhập & Kết thúc trận (`LoginScene` & `PopupEndGame`)
- Đối chiếu `SplashScene.unity` / `PopupSelectCharacter.prefab` với `LoginScene.unity` & `LoginSceneController.cs`.
- Đối chiếu `PopupEndGame` (Thắng / Thua / Hòa, 1–3 sao PvE, danh sách vật phẩm/mảnh/vàng/EXP rơi ra, cộng/trừ cúp PvP, nút Chơi lại / Ải tiếp / Về Sảnh) với `BattleHUD.cs` & `GameManager.cs`.

### M3. Các tính năng / Sub-Popup có trong APK nhưng còn thiếu hoặc mới là stub
Kiểm tra toàn bộ `Resources/prefabs/` và `Scene/` trong `MetaBomb_Exported` xem những màn/chức năng offline nào chưa có hoặc mới chỉ có khung:
- **Bảng Ngũ Hành / Ngọc (`TAB_JADE_TABLE`):** `PopupEquipController.cs` có 8 tab (`TAB_JADE_TABLE = 4`) — kiểm tra xem APK có database/prefab nào cho Ngọc/Ngũ Hành và `BoomBa` đang làm tới đâu.
- **Thú cưỡi / UFO (`TAB_UFO` & `ufo.txt`):** Kiểm tra logic trang bị, nâng cấp, cộng chỉ số và hiển thị/hiệu ứng trong trận.
- **Phòng Boss (`RoomBossScene.unity`) & Phòng Chiến Bang (`RoomWarClanScene.unity`) & Chọn đồ trước trận (`PopupChooseEquip.prefab`):** Đối chiếu luồng và UI với bản hiện tại.
- **Các popup phụ:** `ToolTipReviewPet`, `PopupPetFood`, `InfoPlayerCommon`, `PopupChangeAvatar`, `ShopMaterial`, `GiftCode` — có tính năng nào bấm vào chỉ là text giả lập hoặc thiếu logic thật không?

### M4. Đối chiếu toàn diện Database (`Resources/pack/database/*.txt` vs `Assets/BoomBaAssets/Database/`)
- Liệt kê danh sách file database trong APK vs trong `BoomBa`.
- Kiểm tra file nào có trong APK nhưng chưa được nạp/sử dụng trong C#, hoặc các trường dữ liệu quan trọng bị bỏ qua/hardcode (giá shop, phần thưởng ải PvE 140 màn, phần thưởng Boss/Hoạt động, tỉ lệ rơi mảnh Pet/Hero/Bom, điều kiện nâng cấp Bom/Hero/Pet/Avatar/Gadget).

### M5. Đối chiếu Asset, VFX & SFX
- So sánh danh sách Spine effect (`Resources/pack/spine/effect/` & `Resources/spine/effect/`) và âm thanh (`Sounds/`) giữa APK và `BoomBa`: hiệu ứng kỹ năng/bom/nổ/bẫy/nâng cấp/mở rương nào có asset gốc trong APK nhưng chưa được gắn vào gameplay hoặc UI?
- Quét các UI còn dùng `sprite == null` (ô vuông màu/trắng thô) hoặc placeholder text kỹ thuật lộ ra cho người chơi.

### M6. Vòng lặp kinh tế & Trải nghiệm chơi Offline xuyên suốt (End-to-End Progression)
- Mô phỏng logic người chơi mới chơi hoàn toàn offline từ Lv.1:
  - Có kiếm đủ **Mảnh Pet** và **Đá tiến hóa (`BoomBa_GemMega`)** để nâng Pet lên **5 Sao** (tiến hóa **Gấu Tồ → Gấu Bắc Cực `400`**, `3→300`, `6→600`, `11→1100`) một cách tự nhiên không? Hay hiện tại bị kẹt nguồn cung?
  - Có kiếm đủ **Trái cây (`pet.food`)**, **Nguyên liệu tinh luyện (`material.json`)**, **Bùa may mắn**, **Vé càn quét**, **Thể lực** để vượt 140 ải Chiến dịch và chơi hết các Hoạt động không?
  - Có bất kỳ `PlayerPrefs` key nào bị đặt lệch tên giữa các script (ví dụ script A ghi key X, script B đọc key Y) không?

---

## 6. ĐỊNH DẠNG ĐẦU RA BẮT BUỘC
Ghi toàn bộ báo cáo vào file:
`/home/thanh/Documents/1.Projects/BoomBa/docs/OFFLINE_GAP_RESEARCH_REPORT.md`

Cấu trúc báo cáo bắt buộc gồm 4 phần:
1. **Bảng tổng quan độ hoàn thiện Offline theo từng Module (M1–M6):** `% ước lượng`, số `P0 / P1 / P2 / MISSING_FEATURE`, nhận xét 1 dòng.
2. **Danh sách chi tiết toàn bộ phần còn thiếu & sai lệch** theo bảng:
   `| ID | Mức độ | Module | Bằng chứng APK gốc (file/dòng/key) | Hiện trạng BoomBa (file/dòng) | Mô tả sai lệch/thiếu | Đề xuất sửa chuẩn APK |`
3. **Báo cáo vòng lặp kinh tế & PlayerPrefs key audit (M6):** Chỉ rõ mọi nút thắt tài nguyên hoặc lệch key.
4. **Lộ trình triển khai theo từng gói nhỏ (`PACK_01`, `PACK_02`, ...):** Sắp xếp theo thứ tự ưu tiên từ cao xuống thấp, mỗi gói tối đa 3–5 file C#/Scene để agent có Unity thực thi và chụp ảnh Play Mode kiểm chứng từng gói một.

Hãy bắt đầu ngay từ Bước 1 và chỉ dừng khi đã hoàn thành đầy đủ báo cáo lưu tại `/home/thanh/Documents/1.Projects/BoomBa/docs/OFFLINE_GAP_RESEARCH_REPORT.md`.
