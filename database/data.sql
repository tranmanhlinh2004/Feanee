INSERT INTO Role 
values
(N'Admin'),
(N'Nhân viên'),
(N'Khách hàng')
INSERT INTO Account (UserName, Password, Fullname, Email, Phone, Role_id, IsActive)
VALUES
('manhlinh', '2004', N'Trần Mạnh Linh', 'abc@gmail.com', '01234', 1, 1),
('thaihung', '2005', N'Thái Ngô Hưng', 'abcd@gmail.com', '01134', 2, 1),
('trungthuan', '2005', N'Phan Trung Thuận', 'abcde@gmail.com', '03456', 3, 1),
('trungthuan', '2005', N'Phan Trung Thuận', 'abcde@gmail.com', '03456', 3, 1);
select * from Account
INSERT INTO Staff (UserName, Password, Fullname, Email, Phone, Role_id, IsActive)
VALUES
-- Quản lý (Role_id = 1)
('admin', '123456', N'Nguyễn Văn Quản', 'quanly1@gmail.com', '0900000001', 1, 1),
('admin1', '123456', N'Trần Thị Điều', 'quanly2@gmail.com', '0900000002', 1, 1),

-- Nhân viên (Role_id = 2)
('staff01', '123456', N'Lê Văn Nhân', 'nhanvien1@gmail.com', '0900000003', 2, 1),
('staff02', '123456', N'Phạm Thị Lan', 'nhanvien2@gmail.com', '0900000004', 2, 1),
('staff03', '123456', N'Hoàng Văn Hùng', 'nhanvien3@gmail.com', '0900000005', 2, 1),
('staff04', '123456', N'Đỗ Thị Mai', 'nhanvien4@gmail.com', '0900000006', 2, 1),

-- Khách hàng (Role_id = 3)
('cus01', '123456', N'Nguyễn Minh Anh', 'khach1@gmail.com', '0900000007', 3, 1),
('cus02', '123456', N'Võ Thanh Tùng', 'khach2@gmail.com', '0900000008', 3, 1),
('cus03', '123456', N'Bùi Thị Ngọc', 'khach3@gmail.com', '0900000009', 3, 1),
('cus04', '123456', N'Lâm Quốc Bảo', 'khach4@gmail.com', '0900000010', 3, 0);


INSERT INTO ParentMenu (Title, Alias, Levels, ParentMenu_id, IsActive)
VALUES
(N'Trang chủ', 'Home/Index', 1, 1, 1),
(N'Thực đơn', 'Menu/Index', 1, 2, 1),
(N'Giới thiệu', 'About/Index', 1, 3, 1),
(N'Bài viết', 'Blog/Index', 1, 4, 1),
(N'Liên hệ', 'Contact/Index', 1, 5, 1);

INSERT INTO Category
(Title, Alias, Description, Position, SeoTitle, SeoDescription, SeoKeywords, IsActive, CreatedDate, CreatedBy)
VALUES
(N'Tin tức nhà hàng', 'tin-tuc-nha-hang',
 N'Chia sẻ các thông tin mới nhất của nhà hàng', 1,
 N'Tin tức nhà hàng',
 N'Tin tức và hoạt động mới nhất của nhà hàng',
 N'tin tức, nhà hàng, thông báo', 1, GETDATE(), 'Admin'),

(N'Khuyến mãi', 'khuyen-mai',
 N'Các chương trình ưu đãi và giảm giá', 2,
 N'Khuyến mãi hấp dẫn',
 N'Tổng hợp khuyến mãi, ưu đãi dành cho khách hàng',
 N'khuyến mãi, ưu đãi, giảm giá', 1, GETDATE(), 'Admin'),

(N'Ẩm thực', 'am-thuc',
 N'Chia sẻ kinh nghiệm, kiến thức về món ăn', 3,
 N'Ẩm thực Việt Nam và thế giới',
 N'Bài viết về văn hóa ẩm thực và món ngon',
 N'ẩm thực, món ăn, food blog', 1, GETDATE(), 'Admin'),

(N'Công thức nấu ăn', 'cong-thuc-nau-an',
 N'Hướng dẫn chi tiết cách chế biến món ăn', 4,
 N'Công thức món ăn',
 N'Các bước nấu ăn đơn giản, ngon miệng',
 N'nấu ăn, công thức, recipe', 1, GETDATE(), 'Admin'),

(N'Món tráng miệng', 'mon-trang-mieng',
 N'Các món tráng miệng hấp dẫn', 5,
 N'Tráng miệng ngon',
 N'Gợi ý các món ngọt cho bữa ăn hoàn hảo',
 N'dessert, tráng miệng', 1, GETDATE(), 'Admin'),

(N'Đồ uống', 'do-uong',
 N'Các loại nước uống và pha chế', 6,
 N'Đồ uống ngon mỗi ngày',
 N'Các loại nước uống, thức uống healthy',
 N'đồ uống, drinks, beverages', 1, GETDATE(), 'Admin');


INSERT INTO Product (Category_id, ProductName, Alias, Description, Image, Price, Detail, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, IsActive, Star) VALUES
(11, N'Heo quay giòn bì', 'heo-quay', N'Heo quay giòn bì kiểu Hoa', 'heo-quay.jpg', 130000, N'Sốt đậm đà', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(23, N'Bia Heineken', 'bia-heineken', N'Chai Heineiken', 'chaiheineiken.jpg', 35000, N'Bia nhập khẩu cao cấp', GETDATE(), 'Admin', GETDATE(), 'Admin', 1,5),
(14, N'Sữa chua trái cây', 'sua-chua-trai-cay', N'Sữa chua trộn trái cây tươi', 'sua-chua-trai-cay.jpg', 30000, N'Thanh mát tốt cho tiêu hóa', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(9, N'Khoai lang kén', 'khoai-lang-ken', N'Khoai lang kén béo thơm', 'khoai-lang-ken.jpg', 25000, N'Món ăn vặt được yêu thích', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(11, N'Lẩu thái hải sản', 'lau-thai-hai-san', N'Lẩu thái chua cay hải sản', 'lau-thai.jpg', 250000, N'Món cho nhóm 3–4 người', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(23, N'Nước ép táo', 'nuoc-ep-tao', N'Nước ép táo tươi mát', 'nuoc-ep-tao.jpg', 35000, N'Ngon và dễ uống', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(23, N'Trà sen vàng', 'tra-sen-vang', N'Trà sen vàng mát lạnh', 'tra-sen-vang.jpg', 35000, N'Hương vị nhẹ nhàng', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(23, N'Rượu vang đỏ Chile', 'ruou-vang-do', N'Rượu vang đỏ Chile hảo hạng', 'vang-do.jpg', 350000, N'Dành cho bữa tối sang trọng', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(9, N'Nui xào bò', 'nui-xao-bo', N'Nui xào bò thơm ngon', 'nui-xao-bo.jpg', 50000, N'Món ăn tiện lợi', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(11, N'Cơm tấm sườn bì chả', 'com-tam-suon-bi-cha', N'Cơm tấm truyền thống Việt Nam', 'com-tam.jpg', 60000, N'Sườn ướp đậm vị', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(11, N'Cơm chiên dương châu', 'com-chien-duong-chau', N'Cơm chiên dương châu ngon miệng', 'com-chien.jpg', 50000, N'Hợp mọi lứa tuổi', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(14, N'Panna cotta dâu', 'panna-cotta-dau', N'Panna cotta sốt dâu', 'panna-cotta.jpg', 45000, N'Mát lạnh và thơm', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(9, N'Sandwich trứng', 'sandwich-trung', N'Sandwich trứng phô mai', 'sandwich-trung.jpg', 40000, N'Mềm thơm dễ ăn', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(23, N'Trà sữa matcha', 'trasua-matcha', N'Trà sữa matcha béo nhẹ', 'trasua-matcha.jpg', 40000, N'Không quá ngọt', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(10, N'Gỏi cuốn tôm thịt', 'goi-cuon-tom-thit', N'Gỏi cuốn tôm thịt Việt Nam', 'goi-cuon.jpg', 35000, N'Món khai vị tươi ngon', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(10, N'Súp kem nấm', 'sup-kem-nam', N'Súp nấm kem béo nhẹ', 'sup-nam.jpg', 55000, N'Món khai vị kiểu Âu', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(10, N'Rau củ hấp', 'rau-cu-hap', N'Rau củ hấp thanh đạm', 'rau-cu-hap.jpg', 35000, N'Rất tốt cho sức khỏe', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(9, N'Phô mai que', 'pho-mai-que', N'Phô mai que giòn tan béo ngậy', 'pho-mai-que.jpg', 35000, N'Món ăn vặt siêu hot', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(10, N'Bánh xếp Nhật Bản', 'banh-xep-nhat', N'Bánh xếp Gyoza chiên', 'gyoza.jpg', 60000, N'Món khai vị nổi tiếng', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(9, N'Tempura tôm', 'tempura-tom', N'Tôm tempura Nhật Bản', 'tempura-tom.jpg', 45000, N'Giòn rụm', GETDATE(), 'Admin', GETDATE(), 'Admin', 1,5),
(11, N'Sườn nướng BBQ', 'suon-nuong-bbq', N'Sườn nướng BBQ kiểu Mỹ', 'suon-nuong.jpg', 160000, N'Món chính rất được yêu thích', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(9, N'Gà rán', 'ga-ran', N'Gà rán công thức đặc biệt', 'ga-ran.jpg', 45000, N'Gà rán thơm ngon',  GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(10, N'Tôm hấp sả', 'tom-hap-sa', N'Tôm hấp với sả ớt', 'tom-hap-sa.jpg', 70000, N'Thơm ngon và tốt cho sức khỏe', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(11, N'Mực xào sa tế', 'muc-xao-sa-te', N'Mực xào sa tế cay đậm đà', 'muc-xao.jpg', 85000, N'Món chính đậm vị', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(9, N'Bánh mì kẹp thịt', 'banh-mi-kep-thit', N'Bánh mì kẹp thịt đậm đà', 'banh-mi-kep-thit.jpg', 55000, N'Nhân thịt đầy đủ', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(23, N'Pepsi', 'pepsi', N'Pepsi lon 330ml', 'pepsi.jpg', 20000, N'Đồ uống giải khát',  GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(23, N'Trà chanh mật ong', 'tra-chanh-mat-ong', N'Trà chanh mật ong tốt cho sức khỏe', 'tra-chanh.jpg', 30000, N'Rất phù hợp mùa hè', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(9, N'Xúc xích Đức', 'xuc-xich-duc', N'Xúc xích Đức hảo hạng', 'xuc-xich-duc.jpg', 40000, N'Hương vị đặc trưng', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(14, N'Bánh pancake mật ong', 'pancake-mat-ong', N'Pancake mềm thơm phủ mật ong', 'pancake.jpg', 45000, N'Món nhẹ buổi chiều', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(14, N'Rau câu dừa', 'rau-cau-dua', N'Rau câu dừa tươi mát', 'rau-cau.jpg', 25000, N'Thích hợp làm mát', GETDATE(), 'Admin', GETDATE(), 'Admin', 1,4),
(14, N'Bánh flan caramel', 'banh-flan', N'Bánh flan mềm mịn phủ caramel', 'flan.jpg', 25000, N'Món tráng miệng quốc dân', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(14, N'Trà đào cam sả', 'tra-dao-cam-sa', N'Trà đào cam sả mát lạnh', 'tra-dao.jpg', 35000, N'Món giải nhiệt tuyệt vời', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(10, N'Salad trứng', 'salad-trung', N'Salad rau củ với trứng luộc', 'salad-trung.jpg', 45000, N'Healthy và ngon', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(9, N'Thịt viên chiên', 'thit-vien-chien', N'Thịt viên chiên thơm', 'thit-vien-chien.jpg', 22000, N'Món ăn nhanh phổ biến', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(14, N'Bánh crepe sầu riêng', 'crepe-sau-rieng', N'Crepe nhân kem sầu riêng', 'crepe.jpg', 55000, N'Món tráng miệng hấp dẫn', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(10, N'Súp bí đỏ', 'sup-bi-do', N'Súp bí đỏ kem béo nhẹ nhàng', 'sup-bi-do.jpg', 45000, N'Món khai vị thanh đạm', GETDATE(), 'Admin', GETDATE(), 'Admin', 1,5),
(14, N'Bánh su kem', 'banh-su-kem', N'Bánh su kem nhân kem tươi', 'banh-su-kem.jpg', 30000, N'Ngọt nhẹ dễ ăn', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(9, N'Khoai tây chiên', 'khoai-tay-chien', N'Khoai tây chiên giòn rụm', 'khoai-tay-chien.jpg', 30000, N'Món ăn nhanh quốc dân', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(11, N'Đùi gà sốt tiêu đen', 'dui-ga-sot-tieu', N'Đùi gà áp chảo sốt tiêu đen', 'dui-ga.jpg', 95000, N'Món kiểu Âu dễ ăn', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(10, N'Hàu nướng mỡ hành', 'hau-nuong-mo-hanh', N'Hàu nướng topping mỡ hành', 'hau-nuong.jpg', 80000, N'Đậm đà béo thơm', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(11, N'Lẩu gà lá é', 'lau-ga-la-e', N'Lẩu gà lá é thơm đặc trưng', 'lau-ga-la-e.jpg', 220000, N'Món lẩu nổi tiếng Đà Lạt', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(11, N'Cơm gà xối mỡ', 'com-ga-xoi-mo', N'Cơm gà xối mỡ giòn rụm', 'com-ga-xoi-mo.jpg', 55000, N'Món chính thơm ngon', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(14, N'Chè thái', 'che-thai', N'Chè thái trái cây tươi mát', 'che-thai.jpg', 35000, N'Món tráng miệng được yêu thích', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(10, N'Thịt nguội tổng hợp', 'thit-nguoi-tong-hop', N'Thịt nguội và phô mai tổng hợp', 'thit-nguoi.jpg', 95000, N'Món sang trọng', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(23, N'Sinh tố xoài', 'sinh-to-xoai', N'Sinh tố xoài tươi thơm ngọt', 'sinh-to-xoai.jpg', 35000, N'Món uống trái cây bổ dưỡng', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(11, N'Phở bò tái', 'pho-bo-tai', N'Phở bò tái truyền thống Hà Nội', 'pho-bo-tai.jpg', 60000, N'Nước dùng thanh ngọt', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(14, N'Bánh mousse chanh dây', 'mousse-chanh-day', N'Mousse chanh dây chua nhẹ', 'mousse.jpg', 45000, N'Mềm mịn và thơm', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(9, N'Pizza mini', 'pizza-mini', N'Pizza mini nhiều vị', 'pizza-mini.jpg', 35000, N'Rất phù hợp ăn vặt', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(9, N'Cá viên chiên', 'ca-vien-chien', N'Cá viên chiên giòn', 'ca-vien-chien.jpg', 20000, N'Rẻ và ngon', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(11, N'Gà kho gừng', 'ga-kho-gung', N'Gà kho gừng cay nhẹ', 'ga-kho-gung.jpg', 55000, N'Món cơm gia đình', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(14, N'Bánh mochi kem', 'mochi-kem', N'Mochi kem dẻo mềm nhiều vị', 'mochi-kem.jpg', 45000, N'Món Nhật Bản nổi tiếng', GETDATE(), 'Admin', GETDATE(), 'Admin',1,5),
(11, N'Thịt kho trứng', 'thit-kho-trung', N'Thịt kho tàu vị truyền thống', 'thit-kho-trung.jpg', 55000, N'Món cơm trưa quen thuộc', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(10, N'Salad cá ngừ', 'salad-ca-ngu', N'Salad cá ngừ tươi mát', 'salad-ca-ngu.jpg', 55000, N'Healthy bổ dưỡng', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4),
(9, N'Sandwich thịt nguội', 'sandwich-thit-ngui', N'Sandwich thịt nguội truyền thống', 'sandwich-thit-nguoi.jpg', 45000, N'Món ăn nhanh tiện lợi', GETDATE(), 'Admin', GETDATE(), 'Admin', 1,4),
(23, N'Bia Tiger', 'bia-tiger', N'Bia Tiger bạc lon 330ml', 'tiger.jpg', 25000, N'Hợp tiệc và ăn nhậu', GETDATE(), 'Admin', GETDATE(), 'Admin',1,4);
INSERT INTO Blog (Title, Alias, Category_id, Descipption, Detail, Image, SeoTitle, SeoDescription, SeoKeywords, CreatedDate, CreatedBy)
VALUES
(N'5 Mẹo chọn nguyên liệu tươi ngon mỗi ngày', 'meo-chon-nguyen-lieu', 1, N'Hướng dẫn chọn thực phẩm chuẩn sạch', N'Bài viết chi tiết về cách chọn rau củ và thịt tươi', 'nguyenlieutuoingon.jpg', N'Mẹo chọn nguyên liệu', N'Chọn nguyên liệu tươi', N'nguyên liệu, thực phẩm sạch', GETDATE(), 'Admin'),

(N'Bí mật đằng sau món phở bò trứ danh', 'bi-mat-mon-pho-bo', 4, N'Cách chế biến phở bò chuẩn vị Hà Nội', N'Chi tiết công thức nấu phở bò truyền thống', 'bimatphobo.jpg', N'Phở bò Hà Nội', N'Cách nấu phở bò', N'phở bò, ẩm thực Hà Nội', GETDATE(), 'Admin'),

(N'Tại sao đồ nướng luôn hấp dẫn?', 'tai-sao-do-nuong-hap-dan', 3, N'Khám phá sức hút của các món nướng', N'Giải thích khoa học đằng sau mùi vị hấp dẫn', 'doannuong.jpg', N'Món nướng hấp dẫn', N'Đồ nướng', N'nướng, BBQ', GETDATE(), 'Admin'),

(N'10 Món ăn sáng tốt cho sức khỏe', 'mon-an-sang-tot-cho-suc-khoe', 3, N'Gợi ý bữa sáng bổ dưỡng', N'Chi tiết các món ăn giúp tăng năng lượng', 'banh-mi-kep-thit.jpg', N'Món sáng bổ dưỡng', N'Healthy breakfast', N'ăn sáng, sức khỏe', GETDATE(), 'Admin'),

(N'Pasta Ý – Món ăn quốc dân thế giới', 'pasta-y-mon-an-quoc-dan', 3, N'Lịch sử và sự phát triển của pasta', N'Pasta – biểu tượng ẩm thực Ý', 'pasta.jpg', N'Pasta Ý', N'Lịch sử pasta', N'pasta, món Ý', GETDATE(), 'Admin'),

(N'Điểm khác biệt giữa pizza Ý và pizza Mỹ', 'pizza-y-va-pizza-my', 4, N'Hai nền văn hóa, hai phong cách pizza', N'Phân tích sự khác nhau về bột, topping, cách nướng', 'sosanhpizza.jpg', N'Pizza Ý và Mỹ', N'So sánh pizza', N'pizza, ẩm thực Ý', GETDATE(), 'Admin'),

(N'Làm sao để bảo quản thực phẩm lâu hơn?', 'bao-quan-thuc-pham', 4, N'Mẹo giữ thực phẩm tươi lâu', N'Ứng dụng công nghệ bảo quản hiện đại', 'baoquanthucpham.jpg', N'Bảo quản thực phẩm', N'Cách bảo quản', N'bảo quản, nguyên liệu', GETDATE(), 'Admin'),

(N'5 Loại gia vị giúp tăng hương vị món ăn', 'gia-vi-tang-huong-vi', 4, N'Các loại gia vị nên có trong bếp', N'Chi tiết công dụng từng loại gia vị', 'giavi.jpg', N'Gia vị món ăn', N'Gia vị nấu ăn', N'gia vị, ẩm thực', GETDATE(), 'Admin'),

(N'Ưu điểm của chế độ ăn nhiều rau xanh', 'che-do-an-rau-xanh', 1, N'Rau xanh và lợi ích sức khỏe', N'Tác dụng của rau củ với cơ thể', 'thucphamrauxanh.jpg', N'Chế độ ăn rau xanh', N'Lợi ích rau xanh', N'healthy, rau xanh', GETDATE(), 'Admin'),

(N'Cách làm nước sốt BBQ tại nhà', 'nuoc-sot-bbq', 4, N'Nước sốt BBQ chuẩn Mỹ', N'Hướng dẫn công thức BBQ dễ làm', 'blog10.jpg', N'nuocsot.jpg', N'Công thức BBQ', N'BBQ, sốt, món nướng', GETDATE(), 'Admin');



select * from Blog

select * from CartItems

INSERT INTO Vouchers
(Code, DiscountType, DiscountValue, MaxDiscount, MinOrderAmount, Quantity, UsedCount, StartDate, EndDate, IsActive)
VALUES
('SALE5',     'Percent', 5,   30000, 100000, 200, 0, '2026-01-01', '2026-12-31', 1),
('SALE10',    'Percent', 10,  50000, 200000, 150, 0, '2026-01-01', '2026-12-31', 1),
('SALE15',    'Percent', 15,  70000, 300000, 100, 0, '2026-01-01', '2026-06-30', 1),
('SALE20',    'Percent', 20, 100000, 500000, 80,  0, '2026-01-01', '2026-03-31', 1),

('SAVE30K',   'Amount', 30000, NULL, 150000, 120, 0, '2026-01-01', '2026-12-31', 1),
('SAVE50K',   'Amount', 50000, NULL, 300000, 100, 0, '2026-01-01', '2026-12-31', 1),
('SAVE70K',   'Amount', 70000, NULL, 400000, 80,  0, '2026-01-01', '2026-06-30', 1),
('SAVE100K',  'Amount',100000, NULL, 600000, 50,  0, '2026-01-01', '2026-03-31', 1),

('TET2026',   'Percent', 20, 120000, 500000, 300, 10,'2026-01-20', '2026-02-10', 1),
('NEWYEAR',   'Percent', 25, 150000, 700000, 150, 20,'2026-01-01', '2026-01-15', 1),

('WELCOME',   'Amount', 50000, NULL, 200000, 500, 50,'2026-01-01', '2026-12-31', 1),
('FIRSTBUY',  'Percent', 15,  80000, 250000, 300, 30,'2026-01-01', '2026-12-31', 1),

('VIP100',    'Amount',100000, NULL, 800000, 40,  5, '2026-01-01', '2026-12-31', 1),
('VIP200',    'Amount',200000, NULL,1200000, 20,  2, '2026-01-01', '2026-12-31', 1),

('FLASH10',   'Percent', 10,  40000, 150000, 100, 0, '2026-02-01', '2026-02-05', 1),
('FLASH20',   'Percent', 20,  90000, 400000, 60,  0, '2026-02-01', '2026-02-05', 1),

('EXPIRED1',  'Amount', 50000, NULL, 300000, 50, 50,'2025-01-01', '2025-12-31', 0),
('EXPIRED2',  'Percent', 10,  50000, 200000, 80, 80,'2025-01-01', '2025-12-31', 0),

('STUDENT',   'Percent', 12,  60000, 200000, 200, 15,'2026-01-01', '2026-12-31', 1),
('FREESHIP',  'Amount', 30000, NULL, 100000, 500, 100,'2026-01-01','2026-12-31',1);
