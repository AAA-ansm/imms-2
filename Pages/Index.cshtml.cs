using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;

public class IndexModel : PageModel
{
    public List<string> Attendees { get; set; } = new();
    public List<string> SelectedAttendees { get; set; } = new();

    private readonly IConfiguration _configuration;
    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void OnGet()
    {
        string connStr = _configuration.GetConnectionString("IMMS");
        using var conn = new MySqlConnection(connStr);
        conn.Open();
        string sql = "SELECT 姓名 FROM 人员信息 WHERE 部门 IN ('研发', '总经理')";
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Attendees.Add(reader.GetString("姓名"));
        }
    }
}