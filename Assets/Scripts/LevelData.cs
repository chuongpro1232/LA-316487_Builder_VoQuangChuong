using System;

// Các class này mô tả đúng cấu trúc file JSON của một màn.
// JsonUtility đọc JSON và điền vào các biến có cùng tên.

[Serializable]
public class LevelData
{
    public int size;                                // bảng size x size ô
    public float time;                              // số giây được chơi
    public SwitchData[] switches = new SwitchData[0]; // màn 1 đến 3 không có ghi
    public TrainData[] trains = new TrainData[0];
}

[Serializable]
public class SwitchData
{
    public int cell;   // số ô = hàng * size + cột
    public int dir;    // 0 phải, 1 xuống, 2 trái, 3 lên
}

[Serializable]
public class TrainData
{
    public int[] cells; // ô đầu tiên là ĐẦU tàu
}
