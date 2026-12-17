# AI_LOG

Cột "Bạn phải sửa gì" là NHÁP do AI ghi lại từ những gì thật sự xảy ra lúc làm. Chuong đọc lại, sửa hoặc thêm điều mình tự phát hiện khi chơi thử.

| Việc | Công cụ | AI làm gì | Bạn phải sửa gì |
|---|---|---|---|
| Bước 1: lưới, đọc JSON, vẽ tàu | Claude + MCP for Unity | Viết LevelData.cs, Board.cs, đặt màn 5 vào level_05.json, gắn Board vào scene | Không sửa code. Đối chiếu hình trong Unity với bản web để chắc trục y đã đảo hàng đúng |
| Bước 2: chạm, trượt, dội lại | Claude + MCP for Unity | Viết Train.cs (tàu trượt theo một con số offset trên đường đi), Board nhận chạm và quyết định chạy hay dội | AI ghi sai ví dụ để thử (nói tàu [30, 29] thoát được, thật ra bị tàu [24, 31] chắn), phải sửa lại ví dụ. Project chỉ bật Input System mới nên code đọc chạm phải dùng Pointer, không dùng Input cũ |
| Bước 3: thắng, thua, chơi lại, chuyển màn | Claude + MCP for Unity | Thêm đồng hồ chạy từ lần chạm đầu, trạng thái thắng thua, GameUI.cs với các nút | Khi cửa sổ Unity không được chọn, Play mode đứng hình nên test tự động không chạy; phải bật Run In Background và cho Unity chạy từng khung hình để test |
| Bước 4: ghi, hoàn tác, hết nước đi | Claude + MCP for Unity | Rẽ ở ghi, lật ghi khi đuôi rời, hoàn tác trả ghi về, báo "Hết nước đi" | Không sửa code. Kiểm bằng cách chơi màn 4 sai thứ tự (ra "Hết nước đi"), hoàn tác, rồi chơi đúng thứ tự (thắng) |
| Bước 5: công cụ kiểm tra màn | Claude + MCP for Unity | Viết LevelChecker.cs và menu Tools > Kiểm tra màn; kết quả màn 5 khớp đề (22 thứ tự, 6,25%) | Không sửa code. Dùng số liệu màn 5 trong đề để xác nhận công cụ đúng |
| Bước 5: thiết kế màn 1 đến 4 | Claude + MCP for Unity | Màn 1, 2 vẽ tay; màn 3, 4 sinh ngẫu nhiên rồi lọc bằng công cụ kiểm tra màn | Màn 4 lúc đầu chỉ có 1 thứ tự thắng và 50% kẹt ngay ở nước đầu; giữ lại vì đúng mục đích "tự nhận ra ghi lật", có nút Hoàn tác đỡ |
| Bước 6: build WebGL | Claude + Unity Hub | Cài module WebGL, build, nén zip để đưa lên itch.io | Máy chưa có module WebGL; cài xong lần build đầu vẫn báo "WebGL not supported". Build còn sinh file PerformanceTestRun trong Resources, phải cho git bỏ qua |
| Bước 7: README, AI_LOG | Claude | Viết nháp README và khung AI_LOG | Tự điền tên bài, link itch.io và đọc lại các đoạn đánh dấu NHÁP |
