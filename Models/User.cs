namespace IMMS_WebMVC.Models
{
    public class User
    {
        public int Id { get; set; }
        public string 中文姓名 { get; set; } = string.Empty; // 确保列名与数据库一致
        public string 部门 { get; set; } = string.Empty; // 确保非 null
    }
}