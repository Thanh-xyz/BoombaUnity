# Báo cáo hoàn thành UI_05 (Màn 5: Chiến Dịch Thám Hiểm & Boss Thế Giới)

- **Trạng thái:** `DONE`
- **Unity Console:** `0 errors`
- **2 Ảnh xác nhận:**
  1. [ui05_popup_gate_boss.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui05_popup_gate_boss.png)
  2. [ui05_popup_world_boss.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui05_popup_world_boss.png)

## 1. Hạng mục đã triển khai
- **`IslandMap` (7 Đảo 3D) & `PopupGateBoss` (`1025×590`):**
  - Bản đồ 7 đảo cắt từ `roomscene/map_boss.png` + huy hiệu sao `roomscene/star.png`; bấm vào đảo mở `PopupGateBoss` (`bgr_round_1.png`, `bgr_content_1.png`).
  - Cột trái `ScrollView` gồm 15 hàng `ItemGate` (`btn_type3_2.png`) có 3 sao `star_0/star_1`.
  - Cột phải `BgInfo` (`bgr-popup.png`): khu `Đối thủ` (Spine `Boss01` sống động), khu `Bạn có thể nhận`, 3 nút `Quét 10` (`btn_canquetx10`), `Càn quét` (`btn_canquet`), `Thám hiểm` (`btn_type1_1`), thanh đáy `Bom càn quét` (`the_canquet`) & `Tốn thể lực` (`energy`).
- **`PopupWorldBoss` (`1008×580`) & `PopupRewardWorldBoss` (`673×577`):**
  - Khung tím-xanh `bgr_round_7.png`, tiêu đề cam `#FF9C3E` `"BOSS THẾ GIỚI"`, cột trái `lable_lock.png` lượt đánh + `Add_btn_2.png`, Spine `boss_dark` sống động + nút `icon_info_gift.png` mở `PopupRewardWorldBoss`, đồng hồ xanh lá `#32DD4D`, nút đỏ `Tấn công` (`btn_type1_3.png`), cột phải `RankAtk` (`bgr_content_21.png`) + tiêu đề cyan `#61F9FF` `"Xếp hạng sát thương"` & Top 5 thật.
- Editor Tool: [UI05CampaignWorldBossBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/UI05CampaignWorldBossBuilder.cs) (`BoomBa/UI_05/Build GateBoss & WorldBoss`).

## 2. Kiểm thử Play Mode
- Test mở 7 đảo → `PopupGateBoss` (hiển thị đúng 3 sao Ải 1, 2 sao Ải 2, Spine Boss01) và `PopupWorldBoss` (Boss Bóng Tối Spine, Top 5), **`Unity Console = 0 errors`**.
