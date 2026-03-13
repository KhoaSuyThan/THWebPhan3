USE WebsiteBanhang
GO

-- 1. Thêm dữ liệu vào bảng Categories
INSERT INTO Categories (Name) VALUES 
(N'Điện thoại'),
(N'Laptop'),
(N'Phụ kiện');

-- 2. Thêm dữ liệu vào bảng Products
-- Giả sử ID của Categories sau khi chèn là 1, 2, 3
INSERT INTO Products (Name, Price, Description, ImageUrl, CategoryId) VALUES 
(N'iPhone 15 Pro Max', 34990000, N'Điện thoại cao cấp nhất của Apple năm 2023', '/images/iphone15.jpg', 1),
(N'Samsung Galaxy S24 Ultra', 29990000, N'Flagship mới nhất từ Samsung với AI', '/images/s24.jpg', 1),
(N'MacBook Pro M3', 45000000, N'Laptop hiệu năng cao cho đồ họa', '/images/macbook.jpg', 2),
(N'Dell XPS 13', 32000000, N'Laptop văn phòng sang trọng, mỏng nhẹ', '/images/dellxps.jpg', 2),
(N'Tai nghe AirPods Pro 2', 5990000, N'Tai nghe chống ồn chủ động', '/images/airpods.jpg', 3);

-- 3. Thêm dữ liệu vào bảng ProductImages (Nếu cần)
-- Giả sử ID của Products vừa chèn là 1, 2, 3, 4, 5
INSERT INTO ProductImages (Url, ProductId) VALUES 
('/images/iphone15-back.jpg', 1),
('/images/iphone15-side.jpg', 1),
('/images/s24-detail.jpg', 2);