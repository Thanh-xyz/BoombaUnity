# T-303 — Worker 15 (worker15/gpt-6.3-astra) — qa_matrix_heroes_pets_items
- Exit: `0` | Duration: `292.6s` | ToolCalls: `3` | Retries: `2` | Tokens: `in=32444, out=855`

## Kết quả T-303

| Nhóm đối chiếu | Phạm vi | Kết quả |
|---|---:|---|
| Heroes | 7 | **DIFF** — có 1 sai lệch mô tả thời lượng |
| Pets | 11 | **PASS** — cooldown, duration, effect và range đọc được khớp |
| Battle Items | 11 (18, 38–47) | **PASS có giới hạn** — item IDs/effect khớp; DB không khai báo cooldown, đa số không có range/duration để đối chiếu |

**Sai lệch P1**
- Lá chắn Hero (ID 2): DB ghi **3s** trong mô tả tại `Assets/BoomBaAssets/Database/character.txt:47`, nhưng controller áp dụng **4s** tại `Assets/_Project/Scripts/Player/HeroSkillController.cs:123`. Trường `duration` của DB cũng là 4 tại `character.txt:54`, nên chính DB đang mâu thuẫn nội bộ.

**P0:** Không phát hiện.

**Ghi chú phạm vi:** Controller consumable nằm ở `Assets/_Project/Scripts/Battle/BattleConsumableController.cs` (không phải đường dẫn `Scripts/Player` được nêu). Controller đặt cooldown **6s** cho mọi item tại `BattleConsumableController.cs:32,226`; DB `item_consume.txt` không có trường cooldown để xác nhận giá trị này. Với item 42, controller dùng bán kính 4 tại `BattleConsumableController.cs:203,246`, trong khi ghi chú DB chỉ nêu thời lượng đóng băng 2s (`item_consume.txt:315–320`), không nêu range.
