# AI_LOG

Cột "Bạn phải sửa gì" để trống cho Chuong tự điền sau khi chạy thử.

| Việc | Công cụ | AI làm gì | Bạn phải sửa gì |
|---|---|---|---|
| Bước 1: lưới, đọc JSON, vẽ tàu | Claude + MCP for Unity | Viết LevelData.cs, Board.cs, đặt màn 5 vào level_05.json, gắn Board vào scene | |
| Bước 2: chạm, trượt, dội lại | Claude + MCP for Unity | Viết Train.cs (tàu trượt theo một con số offset trên đường đi), Board nhận chạm và quyết định chạy hay dội | |
| Bước 3: thắng, thua, chơi lại, chuyển màn | Claude + MCP for Unity | Thêm đồng hồ chạy từ lần chạm đầu, trạng thái thắng thua, GameUI.cs với các nút | |
| Bước 4: ghi, hoàn tác, hết nước đi | Claude + MCP for Unity | Rẽ ở ghi, lật ghi khi đuôi rời, hoàn tác trả ghi về, báo "Hết nước đi" | |
| Bước 5: công cụ kiểm tra màn | Claude + MCP for Unity | Viết LevelChecker.cs và menu Tools > Kiểm tra màn; kết quả màn 5 khớp đề (22 thứ tự, 6,25%) | |
| Bước 5: thiết kế màn 1 đến 4 | Claude + MCP for Unity | Màn 1, 2 vẽ tay; màn 3, 4 sinh ngẫu nhiên rồi lọc bằng công cụ kiểm tra màn | |
| Bước 6: build WebGL | Claude + Unity Hub | Cài module WebGL, build, nén zip để đưa lên itch.io | |
| Bước 7: README, AI_LOG | Claude | Viết nháp README và khung AI_LOG | |
