namespace QuanLyKhachSan.UI.Helpers
{
    public static class DialogHelper
    {
        public static void Info(string message, string title = "Thông báo")
            => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Success(string message, string title = "Thành công")
            => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Warn(string message, string title = "Cảnh báo")
            => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Error(string message, string title = "Lỗi")
            => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(string message, string title = "Xác nhận")
            => MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static bool ConfirmDelete(string targetDisplay)
            => MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa {targetDisplay}?\nThao tác này sẽ cập nhật trực tiếp vào cơ sở dữ liệu.",
                "Xác nhận xóa dữ liệu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;

        public static void ShowException(Exception ex, string contextTitle = "Lỗi xử lý nghiệp vụ")
        {
            string msg = ex.InnerException != null &&
                         (ex.GetType().Name.Contains("DbUpdate") || ex.Message.Contains("saving the entity changes"))
                ? ex.InnerException.Message
                : ex.Message;

            if (msg.Contains("REFERENCE constraint", StringComparison.OrdinalIgnoreCase))
                msg = "Không thể xóa hoặc thay đổi bản ghi này vì đang có dữ liệu liên quan tham chiếu (ràng buộc khóa ngoại).";

            MessageBox.Show(msg, contextTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
