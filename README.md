# Ga Nắng

**Võ Quang Chương** · LA-316487_Builder_VoQuangChuong

Game giải đố một chạm bằng Unity 6.3 LTS (6000.3.6f1). Mở `Assets/Scenes/SampleScene.unity` rồi bấm Play. Chọn số màn bên dưới để thử trực tiếp.

## Vì sao chọn Maze Out! – Tap Puzzle?

Em chọn Maze Out! vì em cảm thấy game thú vị, có yếu tố giải đố và không bị chán. Luật chỉ cần một lần chạm nên ai cũng hiểu ngay, nhưng vẫn phải nghĩ xem tàu nào đi trước. Luật gọn cũng giúp em kịp làm trong 72 giờ và có chỗ để thêm ý tưởng của mình là ô chuyển hướng tàu.

## Đã làm được gì và còn thiếu gì?

Em làm được cơ chế chuyển hướng tàu: tàu đi vào ô vàng thì rẽ theo mũi tên, đuôi tàu rời đi thì mũi tên quay ngược lại. Em chưa mở rộng được lưới của trò chơi, lớn nhất mới là 7x7. Lưới lớn hơn thì ô nhỏ lại và khó chạm trên điện thoại, nên cần thiết kế thêm. Em cũng chưa thử trên điện thoại thật.

Chạm đầu hoặc thân tàu để chạy theo mũi tên. Đồng hồ bắt đầu từ lần chạm tàu đầu tiên. Đưa hết tàu ra khỏi bảng trước khi hết giờ để thắng. Tàu đang chạy giữ chỗ trên đường đi và nhả từng ô sau đuôi. Hoàn tác trả tàu và ghi (ô chuyển hướng) về trạng thái trước nước đi, đồng hồ vẫn chạy.

Có 5 màn, chơi lại, chọn màn, báo hết nước đi, âm thanh và kỷ lục cục bộ. Bản này không trừ thời gian khi chạm sai. Cần đối chiếu quy tắc phạt và thời điểm bắt đầu tính giờ với game tham khảo.

## Độ khó tăng như thế nào?

Màn 5 khó hơn màn 1 ở chỗ có chuyển hướng tàu. Màn 1 có 3 tàu và tàu nào cũng thoát được ngay. Màn 5 có 8 tàu và 2 ô chuyển hướng. Mỗi tàu đi qua lại làm đổi đường của tàu sau, nên phải tính thứ tự, đi sai có thể bị kẹt.

Mỗi màn bắt đầu với tất cả các ô được lấp bằng tàu hoặc ghi. Màn 2 có 6 tàu chắn nhau. Màn 3 có 10 tàu gấp khúc nhưng chỉ 2 lựa chọn mở đầu. Màn 4 giảm còn 5 tàu để giới thiệu một ghi. Màn 5 có 24 thứ tự thắng.

Trong Unity, chọn **Tools → Kiểm tra màn** để tạo [báo cáo](LevelReport.md). Bộ giải lưu tập tàu còn lại và hướng từng ghi. Nếu chọn đều trong số tàu thoát được ở mỗi lượt, không hoàn tác và bỏ qua thời gian, xác suất thắng màn 5 là 6,25%. Khi tắt lật ghi, con số này là 100%. Đây là kết quả mô phỏng, không phải tỷ lệ người chơi thực tế.

## Nếu có thêm một tuần?

Em sẽ cố gắng polish game và tạo tool để tăng độ khó cho game. Về polish, em muốn làm hiệu ứng khi tàu rẽ và khi ô đổi hướng rõ hơn, rồi thử trên điện thoại thật. Về tool, hiện em đã có công cụ kiểm tra màn giải được không và có bao nhiêu cách thắng. Em muốn làm thêm phần tự sinh màn rồi xếp theo độ khó.

## Thêm màn và xuất bản

Sao chép `Assets/Resources/Levels/level_01.json` thành `level_06.json` và sửa dữ liệu. Ô được đánh số theo hàng từ góc trên trái, bắt đầu ở 0. Hai ô đầu trong `cells` xác định hướng đầu tàu. Hướng ghi 0, 1, 2, 3 lần lượt là phải, xuống, trái, lên. Chạy công cụ kiểm tra rồi bấm Play. Chọn **Tools → Build WebGL** và nén nội dung `Builds/WebGL` sao cho `index.html` ở gốc ZIP.

Cảnh nền tạo bằng OpenAI ImageGen. Đầu tàu có mũi tên trắng. Thân và khớp nối cùng màu để người chơi dễ lần theo từng đoàn tàu. [Bản vẽ SVG](ArtSource/Trains) gồm 10 phối màu. Các [biểu tượng và biển hiệu nhà ga](ArtSource/Station) cũng được vẽ bằng SVG. Tài nguyên trong game dùng định dạng PNG. Âm thanh được tổng hợp từ sóng sin. Font [Nunito](https://github.com/google/fonts/tree/main/ofl/nunito) dùng trọng lượng 800 theo [SIL OFL](Nunito-OFL.txt). Xem [nhật ký AI](AI_LOG.md).
