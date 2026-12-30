# T-403 — Worker 15 (worker15/gpt-6.3-astra) — qa_boss_monsters_pve_modes_vs_apk
- Exit: `0` | Duration: `561.6s` | ToolCalls: `12` | Retries: `0` | Tokens: `in=45394, out=1477`

## Kết quả QA T-403

**Chưa thể xác nhận parity với APK 1.5.0:** trong workspace hiện tại không có `ExportedUnityProject/.../Assembly-CSharp/BossController.cs`, `MonsterStatus.cs` hoặc `GameState.cs`. Vì vậy các nhận định dưới đây là lỗi logic quan sát được trong bản BoomBa hiện tại, không phải kết luận về sai khác so với APK.

### P1 — Lỗi logic/trải nghiệm nghiêm trọng

1. **Quái gây sát thương mỗi frame khi trùng ô, không có cooldown va chạm** — `Assets/_Project/Scripts/Monster/MonsterController.cs:152-164`  
   Khi đơn vị đội 0 ở cùng ô, `TakeDamage(attackDamage)` được gọi trong mỗi lần `Update()`. Ở 60 FPS, sát thương có thể cộng dồn hàng chục lần mỗi giây và hạ gục người chơi gần như tức thời. Nhánh Burning cũng gọi xử lý thiêu ngay mỗi frame (`:160-162`).  
   **Nghiệm thu:** mỗi lần tiếp xúc chỉ gây sát thương theo cooldown/tần suất thiết kế; giữ nguyên hai nhân vật cùng ô không làm HP tụt theo FPS. Trạng thái Burning chỉ kích hoạt execute theo cơ chế có giới hạn, không lặp mỗi frame.

2. **Độc Tinh Thạch không khớp mô tả phần trăm và chỉ gây sát thương lên người chơi** — `Assets/_Project/Scripts/Core/GameManager.cs:236-246`; mô tả level ở `Assets/_Project/Scripts/UI/ExplorationActivitiesController.cs:197-227`  
   UI mô tả các mức độc 10%, 20%, 35%, 50%, 70%, nhưng battle dùng sát thương cố định `2 + level` mỗi 4 giây. Điều kiện chỉ kiểm tra `playerStats`, nên các đơn vị đồng đội/bot trong trận không chịu độc từ logic này.  
   **Nghiệm thu:** sát thương thực tế phải tương ứng mức phần trăm được chọn và áp dụng đúng đối tượng theo thiết kế hoạt động; kiểm thử đủ 5 level, cả người chơi và đơn vị liên quan.

3. **Chế độ Đi Săn/Tinh Thạch chỉ spawn một đợt quái, không thấy luồng rơi vật phẩm hoặc điểm khi quái chết** — `Assets/_Project/Scripts/Monster/MonsterSpawner.cs:179-220`; `Assets/_Project/Scripts/Monster/MonsterController.cs:292-306`  
   Hai hoạt động tạo một nhóm quái duy nhất lúc bắt đầu. Khi chết, quái chỉ báo mission và `NotifyMonsterDied`; đoạn chết này không gọi drop pickup hay cộng điểm. Phần thưởng hoạt động được trao khi kết thúc trận ở `Assets/_Project/Scripts/Core/GameManager.cs:418-436`, nhưng chưa thấy vòng sinh quái tiếp theo trong các file đã kiểm tra. Đây là vấn đề nghiêm trọng nếu trải nghiệm kỳ vọng săn theo wave hoặc nhận thưởng theo từng quái.  
   **Nghiệm thu:** xác nhận loop/wave được khởi chạy đúng sau khi dọn quái; mỗi quái chết tạo đúng drop/điểm theo thiết kế, không mất hoặc nhân đôi thưởng. Cần đối chiếu APK để chốt hành vi chuẩn.

### Không xếp P0/P1 từ phần đã kiểm tra

- **Boss enrage, shield và telegraph:** có logic chuyển cuồng nộ ở 50% HP, khiên chặn sát thương, vẽ vùng cảnh báo rồi phát nổ (`BossController.cs:98-145`, `:147-156`, `:202-244`, `:246-274`). Chưa đủ bằng chứng để đánh dấu lỗi nghiêm trọng.  
- **Boss Thế Giới 60 giây:** thời lượng 60 giây được thiết lập và hết giờ kết thúc trận thắng (`GameManager.cs:63-66`, `:298-302`).  
- **Zombie Survival:** có lây nhiễm khi tiếp xúc và xét người sống sót lúc hết giờ (`GameManager.cs:249-266`, `:308-317`). Chưa xác minh parity APK.

**Ưu tiên xác minh tiếp:** cung cấp thư mục export APK 1.5.0 để đối chiếu trực tiếp ba file chuẩn; đặc biệt xác nhận tốc độ sát thương va chạm, công thức độc, và quy tắc drop/điểm/wave.
