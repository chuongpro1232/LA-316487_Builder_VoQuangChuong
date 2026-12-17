# Mã_Builder_HọTên: Ghi Tàu

<!-- TODO Chuong: đổi tiêu đề thành tên bài đúng mẫu Mã_Builder_HọTên -->

Puzzle chạm tàu dựa trên luật của **Maze Out! - Tap Puzzle** (Grand Games), làm bằng Unity 6.3 (2D, URP), xuất bản WebGL.

- Chơi thử: <!-- TODO Chuong: link itch.io -->
- Video 1 phút: <!-- TODO Chuong: link video (không bắt buộc) -->

## Cách chơi

- Chạm vào một tàu. Nếu đường thẳng trước đầu tàu trống tới mép bảng, tàu chạy ra ngoài, thân đi theo đầu như rắn.
- Đường bị chắn thì tàu nhích tới chỗ chắn rồi dội lại, tàu chắn nháy đỏ.
- Thắng khi bảng trống. Thua khi hết giờ. Đồng hồ chỉ chạy từ lần chạm đầu tiên.
- **Ghi (màn 4 và 5):** khối vàng có mũi tên. Đầu tàu vào ghi thì rẽ theo mũi tên. Khi đuôi tàu rời ghi, mũi tên lật ngược 180 độ.
- Tàu đang chạy giữ chỗ cả đường của nó, ô nào đuôi đi qua thì nhả ra. Tàu khác cần ô đó phải chờ.
- Có nút Hoàn tác, Chơi lại, Màn tiếp và hàng nút chọn màn 1 đến 5. Khi không tàu nào thoát được, game báo "Hết nước đi".

## Chọn game nào và vì sao

Maze Out! - Tap Puzzle. <!-- NHÁP do AI viết, Chuong đọc lại và sửa theo ý mình -->

Luật gốc rất gọn (chạm, tàu chạy hoặc dội lại) nên làm đủ trong 72 giờ, và mỗi màn chỉ là một file dữ liệu nhỏ nên dễ thêm màn, dễ viết công cụ kiểm tra. Nhưng ở luật gốc, cho một tàu thoát không bao giờ làm bảng khó hơn, nên người chơi gần như không thể thua vì chọn sai thứ tự. Mình muốn thêm một luật nhỏ để thứ tự chạm có ý nghĩa mà vẫn giữ cảm giác "một chạm" của game gốc.

Luật thêm là **ghi tàu tự lật**. Ý tưởng đổi hướng đã có ở game khác (Arrow Tap có ô đổi hướng, Train Car Jam có ghi, Circleline có ghi tự đổi), cái mới ở đây là ghép ghi tự lật vào luật "chạm cho tàu thoát" của Maze Out: ở luật gốc thứ tự chạm gần như không quan trọng, còn khi ghi lật thì thứ tự quyết định thắng thua.

## Làm được gì, chưa làm được gì

Làm được:
- Đủ luật gốc (chạy, dội lại, thắng, thua, chơi lại, chuyển màn) và luật ghi (rẽ, lật, giữ chỗ, hoàn tác, báo hết nước đi).
- 5 màn đọc từ file JSON trong `Assets/Resources/Levels`. Thêm `level_06.json` là có màn 6, không sửa code.
- Công cụ kiểm tra màn: menu **Tools > Kiểm tra màn** trong Unity, ghi kết quả vào `LevelReport.md`.
- Chạy được trên máy tính và điện thoại (chuột và cảm ứng, camera tự vừa màn hình dọc).

Chưa làm được:
- Đồ họa chỉ là khối màu, chưa có âm thanh.
- Chưa kiểm với game gốc: chạm nhầm có bị phạt thời gian không (bản này chỉ dội lại, không phạt).
- Giao diện chữ và nút dùng OnGUI của Unity, chức năng đủ nhưng chưa đẹp.
- Màn 3 và 4 được sinh ngẫu nhiên rồi lọc bằng công cụ kiểm tra màn theo tiêu chí đặt trước, chưa chỉnh tay cho đẹp mắt.
<!-- NHÁP: Chuong thêm điều bạn thấy còn thiếu khi chơi thử -->

## Màn 5 khó hơn màn 1 ở đâu

Số bước tối thiểu luôn bằng số tàu, nên không dùng nó để đo độ khó. Công cụ kiểm tra màn đo thứ khác:

| Màn | Bảng | Tàu | Ghi | Thứ tự thắng | Chạm ngẫu nhiên thắng | Ngõ cụt |
|---|---|---|---|---|---|---|
| 1 | 5x5 | 3 | 0 | 6 | 100% | 0 |
| 2 | 6x6 | 6 | 0 | 60 | 100% | 0 |
| 3 | 7x7 | 10 | 0 | 6 | 100% | 0 |
| 4 | 6x6 | 5 | 1 | 1 | 50% | 1 |
| 5 | 7x7 | 8 | 2 | 22 | 6,25% | 2 |

Tăng độ khó bằng hai cách:
1. **Màn 1 đến 3 (luật gốc):** thêm tàu, thân gấp khúc và chuỗi chặn dài. Ở luật gốc cho một tàu thoát không bao giờ làm bảng khó hơn, nên chạm ngẫu nhiên vẫn thắng 100%. Cái khó là *tìm* tàu thoát được: màn 3 lúc đầu chỉ có 2 tàu thoát được và phải gỡ 8 lượt mới hết.
2. **Màn 4 và 5 (ghi lật):** thứ tự bắt đầu có ý nghĩa. Màn 4 có hai tàu cùng đi qua một ghi, đi sai tàu trước là mắc kẹt ngay, để người chơi tự nhận ra ghi lật. Màn 5 có hai ghi: chạm ngẫu nhiên vào tàu thoát được chỉ thắng 6,25%, trong khi nếu ghi không lật thì thắng 100%. Toàn bộ độ khó đến từ luật lật.

## Có thêm 1 tuần thì làm gì trước

<!-- NHÁP do AI viết, Chuong sửa theo ý mình -->
1. Chơi game gốc để chốt các quyết định còn nghi ngờ (phạt khi chạm nhầm).
2. Thêm hình, âm thanh và hiệu ứng cho tàu, ghi.
3. Cho công cụ kiểm tra màn tự sinh màn theo độ khó mục tiêu, rồi làm thêm màn.

## Cấu trúc code

| File | Việc |
|---|---|
| `Assets/Scripts/LevelData.cs` | Các class mô tả file JSON của màn |
| `Assets/Scripts/Board.cs` | Đọc màn, vẽ, nhận chạm, đồng hồ, thắng thua, ghi, hoàn tác |
| `Assets/Scripts/Train.cs` | Một tàu: tự vẽ, trượt theo đường, dội lại, lật ghi khi đuôi rời ghi |
| `Assets/Scripts/GameUI.cs` | Chữ và nút (OnGUI) |
| `Assets/Scripts/LevelChecker.cs` | Luật đường đi (game và công cụ dùng chung) và bộ giải màn |
| `Assets/Scripts/Editor/LevelCheckerMenu.cs` | Menu Tools > Kiểm tra màn |

Dữ liệu màn: số ô = hàng * size + cột, hàng 0 ở trên cùng. Ô đầu tiên trong `cells` là đầu tàu. `dir` của ghi: 0 phải, 1 xuống, 2 trái, 3 lên.

## Nguồn asset

Không dùng asset ngoài. Tàu, ghi, mũi tên đều vẽ bằng khối vuông tạo trong code. Chữ dùng font mặc định của Unity.

## Dùng AI

Xem `AI_LOG.md`.
