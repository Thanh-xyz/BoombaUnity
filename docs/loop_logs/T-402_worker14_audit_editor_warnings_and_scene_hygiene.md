# T-402 — Worker 14 (worker14/gpt-6.3-astra) — audit_editor_warnings_and_scene_hygiene
- Exit: `0` | Duration: `256.6s` | ToolCalls: `2` | Retries: `0` | Tokens: `in=13969, out=1477`

Tôi sẽ chỉ quét tĩnh bằng Python trong hai thư mục được chỉ định, không gọi Unity MCP và không chỉnh sửa file. Kết quả sẽ tập trung vào API obsolete và file có dấu hiệu tạm/thừa.

**T-402 — Static scan hoàn tất**  
- Phạm vi: `Assets/_Project/Editor/`, `Assets/_Project/Scripts/`
- Tổng cộng: **151 file C#**, **313 file** mọi loại.
- **API Unity 6 obsolete phát hiện:**
  - `TextureImporter.spritesheet`:
    - `Assets/_Project/Editor/P18AuthenticArtBuilder.cs:77`
    - `Assets/_Project/Editor/P18AuthenticArtBuilder.cs:103`
    - `Assets/_Project/Editor/UI13ExplorationRoomBossBuilder.cs:342`
  - `MapThemeAtlasSlicer.cs:62` chỉ là comment chứa chữ `spritesheet`, không phải API.
- **Không phát hiện**:
  - `FindObjectOfType`
  - `FindObjectsOfType`
  - `Resources.FindObjectsOfTypeAll`
  - `PrefabUtility.ReplacePrefab`
- `EditorUtility.SetDirty` và `AssetDatabase.FindAssets` xuất hiện nhiều nơi nhưng không phải nguồn CS0618 Unity 6 trong scan này.
- Không thấy file có tên/path rõ ràng kiểu `tmp`, `temp`, `backup`, `bak`, `old`, `copy`, `unused`, `deprecated`.
- Ứng viên cần kiểm tra thủ công:
  - `Assets/_Project/Editor/Tests/BoomBaRegressionTests.cs` — không có `MenuItem`, `InitializeOnLoad`, `CustomEditor` hoặc entry point editor tương tự; có thể là test/legacy file.
- Các file `Fix`, `Hotfix`, `PolishFix`, `AuditFix` chưa thể kết luận là thừa chỉ bằng scan tĩnh vì có thể được gọi qua menu hoặc workflow thủ công.
- Ưu tiên vòng sau: thay `TextureImporter.spritesheet` bằng API sprite data hiện hành của Unity 6 tại **3 vị trí thực thi** nêu trên.
