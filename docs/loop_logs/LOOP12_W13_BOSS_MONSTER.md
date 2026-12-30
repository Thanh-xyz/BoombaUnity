# LOOP12 W13 — Boss & Monster Bug Hunt

## P2

- **MonsterSpawner.cs:146–151, 261–268; 273–278** — Các vòng spawn tăng `spawned`/trả boss như thể spawn thành công dù `SpawnNormalInternal`/`SpawnBossInternal` trả `null` khi skeleton slot tương ứng null. Một phần quái/boss có thể biến mất âm thầm nhưng banner/đếm spawn vẫn báo thành công. Xảy ra khi mảng `monsterSkeletons` có slot rỗng.

## Không thấy lỗi P0/P1 đã xác nhận

Không thể xác minh sai lệch với `map.txt`/APK chỉ từ ba file mã nguồn được yêu cầu đọc; không kiểm tra nguồn ngoài phạm vi.
