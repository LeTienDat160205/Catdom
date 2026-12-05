# Catdom (Unity 2D)

Dự án học tập xây dựng game giải đố trên lưới. Người chơi điều khiển các hố màu để thu những con mèo cùng màu; mèo đứng yên trên bàn chơi. Sản phẩm đang phát triển.

## Trạng thái hiện tại

- Tạo lưới 2D theo kích thước của từng màn.
- Lưu vị trí, màu của từng mèo và hố cùng sức chứa của hố trong `LevelData`.
- Thiết kế màn bằng lưới trực quan trong Inspector.
- Tạo mèo và hố từ prefab tương ứng với màu được khai báo trong màn.
- Chọn một hố bằng chuột hoặc cảm ứng, vuốt để di chuyển **một ô** theo bốn hướng.
- Hố thu mèo cùng màu; mèo khác màu và hố khác chặn đường. Màn hoàn thành khi thu hết mèo.

Hiện hố đổi vị trí ngay lập tức, chưa có hiệu ứng chuyển động. Các hệ thống màn chơi, giao diện thắng/thua, vật cản và luật đặc biệt vẫn chưa được triển khai.

## Yêu cầu và cách chạy

1. Mở thư mục dự án bằng **Unity 6000.6.2f1**. Dự án dùng **Universal Render Pipeline 2D** và **Input System**.
2. Mở scene `Assets/Scenes/MainScene.unity`.
3. Chờ Unity import và biên dịch, sau đó nhấn **Play**.
4. Bắt đầu kéo chuột hoặc ngón tay **từ vị trí một hố**, rồi thả theo hướng muốn đi. Mỗi lần vuốt, hố đi một ô nếu ô đó hợp lệ.

Trong Editor, thử một lượt chơi bằng chuột trái trong cửa sổ **Game**. Xem **Console** để biết màn đã hoàn thành hoặc dữ liệu màn chưa hợp lệ.

## Tạo và chỉnh sửa màn chơi

Asset mẫu nằm tại `Assets/ScriptableObjects/Level_01.asset`. 
Để tạo màn khác, có thể nhân bản asset này hoặc chọn **Create → Catdom → Level Data** trong cửa sổ Project. Sau đó gán asset mới vào trường **Level Data** của component `LevelSetup` trên object `LevelManager` trong `MainScene`.

Trong Inspector của asset:

1. Nhập **Width** và **Height**. Lưới thiết kế đổi kích thước theo hai giá trị này.
2. Chọn **Place = Cat** hoặc **Hole**, rồi chọn **Color**. Khi đặt hố, nhập thêm **Hole capacity**.
3. Bấm vào một ô để đặt hoặc thay quân tại ô đó; bấm chuột phải để xóa. `C` là mèo, `H` là hố. Tọa độ `(0, 0)` nằm ở góc dưới bên trái.
4. Mở **Raw data / coordinates** nếu muốn xem hoặc sửa trực tiếp các mảng `Cats` và `Holes`.

Mỗi phần tử trong `Cats` tương ứng **một con mèo**. Mỗi phần tử trong `Holes` tương ứng một hố với sức chứa riêng. 
Cần có ít nhất một mèo và một hố; các quân phải nằm trong lưới, không trùng ô, có prefab đúng màu, và tổng sức chứa hố của từng màu phải đủ cho số mèo màu đó. 

`PiecePrefabCatalog` trên `LevelManager` ánh xạ từng màu với prefab mèo và hố. 
Khi thêm màu hoặc prefab, cập nhật bảng này và enum `CatColor`. 

## Cấu trúc chính

| Đường dẫn | Vai trò |
| --- | --- |
| `Assets/Scripts/Data/` | `CatColor`, dữ liệu màn `LevelData` |
| `Assets/Scripts/Grid/` | Tạo lưới, lưu trạng thái ô, đổi tọa độ lưới và thế giới |
| `Assets/Scripts/Level/` | Khởi tạo màn, kiểm tra dữ liệu, ánh xạ prefab |
| `Assets/Scripts/Pieces/` | Dữ liệu mèo và logic di chuyển/thu mèo của hố |
| `Assets/Scripts/Input/` | Chọn hố và nhận hướng vuốt bằng Input System |
| `Assets/Editor/` | Inspector lưới dành riêng cho việc thiết kế `LevelData` |
| `Assets/Prefabs/` | Prefab mèo, hố theo màu và ô lưới |
| `Assets/ScriptableObjects/` | Các asset màn chơi |

`RandomCatSpawner.cs` là thử nghiệm sinh mèo ngẫu nhiên; `MainScene` hiện sử dụng vị trí cố định từ `LevelData`, không chạy spawner này.

## Quy tắc gameplay đang áp dụng

- Mỗi lần vuốt chỉ đi một ô. Hố không ra ngoài bàn hoặc đi vào ô của hố khác.
- Hố không đi vào ô có mèo khác màu; đi vào ô có mèo cùng màu thì thu mèo đó.
- Màn được tính là hoàn thành sau khi thu hết mèo.
- Dữ liệu `capacity` được lưu và bộ đếm của hố tăng khi thu mèo.

## Hướng phát triển

1. Hoàn thiện luật sức chứa, hiển thị số mèo còn cần thu và xử lý khi hố đầy.
2. Thêm chuyển động, hiệu ứng thu mèo và phản hồi khi nước đi bị chặn.
3. Bổ sung giao diện thắng, chơi lại và chuyển màn.
4. Thiết kế các màn có nhiều màu và kiểm tra khả năng giải được của từng màn.

## Ghi chú

Không
