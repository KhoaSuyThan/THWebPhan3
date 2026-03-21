namespace WebsiteBanHang.Models
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public void AddItem(CartItem item)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                Items.Add(item);
            }
        }

        public void RemoveItem(int productId)
        {
            Items.RemoveAll(i => i.ProductId == productId);
        }

        // --- CÁC PHƯƠNG THỨC BỔ SUNG ---

        // 1. Tính tổng tiền của toàn bộ giỏ hàng
        public decimal ComputeTotalValue()
        {
            return Items.Sum(i => i.Price * i.Quantity);
        }

        // 2. Cập nhật số lượng của một sản phẩm đã có trong giỏ
        public void UpdateQuantity(int productId, int quantity)
        {
            var item = Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
            }
        }

        // 3. Xóa sạch giỏ hàng
        public void Clear()
        {
            Items.Clear();
        }

        // 4. Tính tổng số lượng sản phẩm (để hiện lên icon giỏ hàng ở Navbar)
        public int GetTotalQuantity()
        {
            return Items.Sum(i => i.Quantity);
        }
    }
}