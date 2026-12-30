# T-103 — Worker 15 (worker15/gpt-6.3-astra) — original_game_qa_deep_verify
- Exit: `0` | Duration: `406.1s` | ToolCalls: `8` | Retries: `0` | Tokens: `in=45469, out=2579`

## Kết quả vòng 1 — T-103

Đã đối chiếu read-only BoomBa với APK 1.5.0 và dữ liệu/script MetaBomb. Không sửa file, không gọi UnityMCP, không mở scene `.unity`.

### Sai lệch đã xác nhận

- **[P1] | Game gốc (`MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/character.txt:54`; APK tương ứng chưa xác định được dòng dữ liệu) | BoomBa hiện tại (`Assets/StreamingAssets/BoomBaAssets/Database/character.txt:54`, `Assets/_Project/Scripts/Player/HeroSkillController.cs:116-129`) |** Mô tả skill Lá chắn nói giảm 95% sát thương trong **3 giây**, nhưng dữ liệu hiệu lực đặt `duration: 4`; BoomBa áp dụng buff 4 giây. **Tiêu chí Vòng 2:** kích hoạt skill Hero ID 2, đo thời điểm bắt đầu/kết thúc giảm sát thương; hiệu lực phải đúng thời lượng mà bản gốc thực sự dùng. Cần xác minh 3s mô tả hay 4s trường dữ liệu là chuẩn trước khi sửa.

- **[P1] | Game gốc (`ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/Bomb.cs:3-30`; lớp Bomb APK chỉ chứa dữ liệu, không có công thức sát thương trong file này) | BoomBa hiện tại (`Assets/_Project/Scripts/Bomb/Bomb.cs:382-396`) |** Chưa thể xác nhận `ComputeDamage()` khớp bản gốc: Bomb APK 1.5.0 ở đường dẫn được cung cấp không chứa logic tính damage, nên không có căn cứ để đối chiếu công thức `0.35 × AttackPower + bombBonus` hoặc nhánh quái `0.22 × baseAtk`. **Tiêu chí Vòng 2:** tìm/khôi phục nguồn logic sát thương gốc từ script liên quan hoặc dữ liệu runtime; với cùng ATK, cấp bom và loại mục tiêu, so damage thực tế qua nhiều mẫu và ghi rõ phép làm tròn, bonus, mức sàn.

### Chưa kết luận là sai lệch

- Ba file dữ liệu **`character.txt`, `pet.txt`, `item_consume.txt`** của BoomBa và MetaBomb có cùng nội dung theo so sánh byte/text; không thấy chênh lệch dữ liệu tĩnh trong ba file. Việc này **không xác nhận** hiệu ứng gameplay/VFX/SFX đã triển khai khớp.
- `ElementSystem.cs` hiện dùng vòng khắc hệ Sét → Nước → Lửa → Cây → Đất → Sét, hệ số `1.25/0.85/1.0` (`Assets/_Project/Scripts/Data/ElementSystem.cs:89-109`). Chưa tìm thấy logic ngũ hành tương ứng trong APK 1.5.0 để xác nhận đối chiếu.
- APK có mã trạng thái `GLOVES`, `PUSH_BOMB`, `CHAOTIC`, `AUTO_BOOMB`, `RADAR`, `BURNING` (`PlayerStatus.cs:11-47`) và xử lý trạng thái ở `PlayerController.cs`/`GameState.cs`, nhưng chưa đủ bằng chứng đã trích dẫn được để đưa ra sai lệch cụ thể về cua góc, đá/ném bom, cứu người cháy hoặc VFX/SFX.
- Chưa xác nhận được chênh lệch cooldown/thời lượng/phạm vi của đủ 7 Hero Skills, 11 Pet Skills và 11 Battle Items. Việc dữ liệu tĩnh khớp không loại trừ sai lệch trong code thực thi.

**Ưu tiên Worker 13/14:** xử lý xác minh thời lượng Lá chắn 3s/4s trước; tiếp đó cần đối chiếu runtime/source cho damage và các tương tác chiến đấu trước khi chốt sai lệch.
