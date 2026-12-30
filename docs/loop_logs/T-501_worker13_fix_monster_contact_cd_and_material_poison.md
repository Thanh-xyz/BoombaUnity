# T-501 — Worker 13 (worker13/gpt-6.3-astra) — fix_monster_contact_cd_and_material_poison
- Exit: `0` | Duration: `187.3s` | ToolCalls: `8` | Retries: `0` | Tokens: `in=26633, out=1898`

Mình sẽ đọc đủ đúng 3 file trong phạm vi, kiểm tra kiểu/tên biến thực tế rồi sửa và rà lại diff để tránh ảnh hưởng file khác.

Đã sửa BUG-011 và BUG-012, đồng thời thêm Unit Test #12 trong đúng 3 file được phép:

- `MonsterController.cs`: thêm cooldown va chạm 1 giây; sát thương chạm hoặc kết liễu khi đang cháy chỉ xử lý khi cooldown hết.
- `GameManager.cs`: thêm `ComputeMaterialPoisonDamage` theo tỷ lệ từng cấp và áp dụng tick độc mỗi 4 giây cho mọi unit đội 0 còn sống.
- `BoomBaRegressionTests.cs`: thêm kiểm tra sát thương ở cấp 1, 3, 5 và đảm bảo tối thiểu 1 khi HP tối đa là 10.

Đã xác nhận `UnitStats.MaxHp` tồn tại và `git diff --check` thành công. Chưa chạy Unity test/compile. Trạng thái Git có một số thay đổi sẵn có ngoài phạm vi; tôi không chỉnh sửa các thay đổi đó.
