# Audit Report B3 (pve_boss_monsters_campaign_ai)
- Worker: `worker13/gpt-6.3-astra` | Exit: `0` | Duration: `428.5s` | ToolCalls: `5` | Retries: `2` | Tokens: `in=63715, out=4553`

Mình sẽ chỉ đọc các file C#/DB được phép, bỏ qua toàn bộ `.unity`, và đối chiếu trực tiếp mã hiện tại với hai nguồn gốc. Giới hạn công cụ sẽ được giữ ở mức tối đa 5–6 lượt.

## 1. Parity Score & Những gì đã chuẩn gốc

**Parity ước tính: 45%.** Điểm này phản ánh phạm vi B3: dữ liệu và map đã được sao chép tốt, nhưng có sai lệch thực trong cách dùng dữ liệu, combat PvE và một số hành vi AI.

**Đã chuẩn gốc:**
- `Assets/BoomBaAssets/Database/map.txt` trùng byte với MetaBomb `Resources/pack/database/map.txt`; cả hai có **252 bản ghi `gate_boss`**, gồm stage 1–70, 1001–1070 và hoạt động 2700+.
- `element_monster.json` trùng byte với nguồn MetaBomb.
- Có đủ **267 `map_*.json`** ở cả hai bên; các map mẫu 1, 2, 10, 70, 1001, 1070, 2700–2704 trùng byte.
- Mã hiện tại đã có đường đi cho campaign, Đi Săn, Tinh Thạch, World Boss, Zombie Survival và Bang Chiến; Boss có ngưỡng Enrage 50% cùng Telegraph/Danger Cells; Bot có tránh ô nguy hiểm, đi về vùng giữa khi Sudden Death và gọi một số Hero Skill.

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI

- **[P1] PvE bỏ qua HP/ATK thật trong `map.txt`, tự thay bằng chỉ số nhỏ hơn nhiều** | Mảng: `Logic`
  - **Game gốc:** MetaBomb `Assets/Resources/pack/database/map.txt`, bản ghi `gate_boss`: stage 1 có monster 1 với `hp=80`, `atk=13`; stage 10 có boss 3 với `hp=1000`, `atk=150`; stage 70 có boss 28 với `hp=5000000`, `atk=72999`; stage 1001 có monster 1 `hp=160`, `atk=27`.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Monster/MonsterSpawner.cs:124–140` đọc `m.id` nhưng tính `scaledHp/scaledAtk` bằng công thức cố định ở dòng 133–134; không dùng `m.hp`/`m.atk`. Ví dụ stage 1 được spawn với 60 HP/12 ATK thay vì 80/13. Stage 10 boss 3 bị gán công thức boss theo đảo thay vì HP/ATK trong DB.
  - **Cách sửa chuẩn gốc:** Spawn từng quái với `m.hp` và `m.atk` trong `gate_boss`; chỉ áp hệ số Siêu Khó nếu có bằng chứng hệ số chính xác từ nguồn gốc, không tự suy ra bằng công thức tuyến tính.

- **[P1] Quái ID 16–28 bị ép dùng Spine ID 1–15** | Mảng: `Asset/Logic`
  - **Game gốc:** MetaBomb `Assets/Scripts/Assembly-CSharp/ItemMapBossController.cs:80–115` ánh xạ các Boss 3, 6, 9, 12, 15, 25, 28 tới Spine tương ứng, bao gồm `25/skeleton` và `28/Boss_earless`.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Monster/MonsterSpawner.cs:36–37` khai báo mảng **15** skeleton; dòng 130 clamp `rawId` vào độ dài mảng. Do đó ID 16–28 không thể chọn skeleton cùng ID và bị thay bằng skeleton 15. `MonsterController.Initialize` nhận skeleton đó tại `Assets/_Project/Scripts/Monster/MonsterController.cs:54–60`.
  - **Cách sửa chuẩn gốc:** Cung cấp roster đầy đủ theo ID quái 1–28 và ánh xạ ID ổn định; không clamp ID gameplay vào mảng 15 Spine.

- **[P1] Boss trong stage thường bị phân loại Boss chỉ vì stage chia hết cho 10** | Mảng: `Logic`
  - **Game gốc:** MetaBomb `map.txt` định nghĩa đội hình và chỉ số từng stage. Ví dụ stage 10 có hai quái ID 1, 2 và boss ID 3; stage 70 có quái 26, 27 và boss 28.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Monster/MonsterSpawner.cs:120,132–140` đánh dấu **phần tử đầu tiên** là Boss ở mọi stage chia hết cho 10, ngoài danh sách ID Boss hard-code. Với stage 10/70, phần tử đầu tiên là quái thường trong DB, nhưng bị spawn thành Boss và nhận công thức HP/ATK Boss.
  - **Cách sửa chuẩn gốc:** Xác định Boss bằng dữ liệu monster thực tế của stage/ID Boss, không dùng vị trí phần tử đầu tiên làm điều kiện Boss.

- **[P1] Điều kiện 3 sao và giới hạn lượt PvE là luật tự đặt, không khớp trường dữ liệu gốc** | Mảng: `Logic/UI`
  - **Game gốc:** MetaBomb `map.txt` có dữ liệu stage như `times_atk` và `energy`: stage 1 có `times_atk="-1"`, `energy="1"`; stage 1001 có `times_atk="3"`, `energy="5"`. `ItemMapBossController.cs:122–163` thể hiện trạng thái hoàn thành/3 sao theo dữ liệu trạng thái gate.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/UI/CampaignPanelController.cs:278–295` áp giới hạn **3 lượt mỗi ngày** và tiêu **5 stamina** cho mọi stage. `QuickSweep` ở dòng 155 yêu cầu đã có 3 sao. `Assets/_Project/Scripts/Core/GameManager.cs:367–375` tự định nghĩa sao theo tỷ lệ thời gian còn lại (60%/30%).
  - **Cách sửa chuẩn gốc:** Dùng `times_atk`, `energy`, điều kiện thắng và quy tắc sao tương ứng của gate; bỏ điều kiện phổ quát 3 lượt/5 stamina và mốc thời gian nếu không có căn cứ từ APK/DB.

- **[P1] Reward càn quét và reward thua được thay bằng giá trị tự đặt** | Mảng: `Logic`
  - **Game gốc:** MetaBomb `Assets/Resources/pack/database/map.txt` lưu reward từng gate (`gold`, `exp`) và `drop_item`; ví dụ stage 1 là 100 Gold/10 EXP, stage 10 là 201/23, stage 1001 là 120/15.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/UI/CampaignPanelController.cs:177–183` dùng reward DB khi có, nhưng fallback là 1200 Gold/60 EXP; dòng 180 nhân thẳng số lần quét và không xử lý `drop_item`. `Assets/_Project/Scripts/Core/GameManager.cs:442–445` thưởng cố định 200 Gold/30 EXP khi thua.
  - **Cách sửa chuẩn gốc:** Đối chiếu reward thắng/thua và drop với logic thưởng APK; không dùng fallback hoặc reward thua cố định nếu không có nguồn xác nhận.

- **[P1] Boss được gắn một đòn AoE chữ thập chung thay cho hành vi Boss gốc** | Mảng: `Logic`
  - **Game gốc:** APK `Assets/Scripts/Assembly-CSharp/BossController.cs:37–52, 116–127` khóa/nhả di chuyển theo animation Attack và hoàn tất animation; `MonsterStatus.cs:11–21` có các trạng thái immortal, attack và Boss damage. Bản gốc không chứng minh một đòn cross-blast dùng chung cho mọi Boss.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Monster/BossController.cs:202–242` khiến mọi Boss chọn animation từ cùng danh sách, Telegraph cùng kiểu và gọi `SpawnCrossExplosion`; Enrage tăng range/damage theo cùng mẫu ở dòng 221–238. Cơ chế Shield cũng được kích hoạt theo timer ở dòng 96–115.
  - **Cách sửa chuẩn gốc:** Tách hành vi theo Boss/animation và dữ liệu gốc; chỉ giữ đòn, shield hoặc Enrage khi xác minh được từ code/DB gốc tương ứng.

- **[P2] Bot chỉ chủ động dùng một nhóm Hero Skill; chưa thấy wiring dùng Pet Skill/Item trong luồng quyết định** | Mảng: `Logic`
  - **Game gốc:** APK không có `BotAI.cs` trong thư mục Assembly-CSharp đã đối chiếu; vì vậy không đủ bằng chứng để khẳng định Bot gốc có chính xác bộ hành vi né bom/né bẫy hoặc dùng skill/item nào.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/AI/BotController.cs:127–139` giới hạn Hero Skill ở ID `{1,2,3,4,6}`. Luồng quyết định tại dòng 295–429 chọn Hide/Wait/Kill/Item/Explore; không gọi Pet Skill hoặc consumable trong các đoạn này.
  - **Cách sửa chuẩn gốc:** Đối chiếu thêm hành vi server/APK có căn cứ trước khi kết luận thiếu tính năng gốc; nếu phạm vi sản phẩm yêu cầu Bot dùng Pet Skill/Item thì nối theo điều kiện và cooldown tương ứng, không suy đoán cơ chế APK.

## 3. Asset gốc cần trích xuất thêm

- **Spine quái/Boss ID 16–28, ưu tiên 25 và 28:** `MetaBomb_Exported/ExportedProject/Assets` cần được kiểm kê/copy theo roster ID để thay thế giới hạn 15 skeleton hiện tại. Bằng chứng tham chiếu: `ItemMapBossController.cs:107–115` dùng `25/skeleton` và `28/Boss_earless`.
- `map.txt`, `element_monster.json` và các map đã kiểm tra **không cần trích xuất lại**: nội dung hiện tại khớp byte với MetaBomb.
