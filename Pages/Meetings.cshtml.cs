using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient; // 引入 MySQL 数据库支持
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class MeetingsModel : PageModel
{
    // 会议信息
    public string MeetingLocation { get; set; } = "会议室 A";
    public DateTime? MeetingTime { get; set; } = DateTime.Now;

    // 动态加载的会议人员
    public Dictionary<string, List<string>> ParticipantsByDepartment { get; set; } = new();

    // 用户选择的会议人员
    [BindProperty]
    public List<string> SelectedParticipants { get; set; } = new();

    // 会议议程
    public List<AgendaItem> MeetingAgenda { get; set; } = new()
    {
        new AgendaItem
        {
            Title = "议程 1：王晓峰整体汇报项目进度（5 分钟）",
            NestedItems = new List<AgendaItem>
            {
                new AgendaItem
                {
                    Title = "1）上次会议决议执行情况：",
                    SubItems = new List<string>
                    {
                        "a) 体验开发组：代码至 TFS 的 repos；",
                        "b) 模型开发组：",
                        "c) 算力管理组："
                    }
                },
                new AgendaItem
                {
                    Title = "2）项目整体进度：",
                    SubItems = new List<string>
                    {
                        "a) 体验开发：代码为实验性质，预计月底实现实际功能 “狗粮”；",
                        "b) 模型开发：迭代周期拟为 2 周 / 轮（前半周训练、后半周评估部署），测试环境部署中；",
                        "c) 文档管理：各小组正完善项目文档，计划下周一定义标准化模板（含需求、技术、测试等）。"
                    }
                }
            }
        },
        new AgendaItem
        {
            Title = "议程 2：各小组负责人详细汇报（每组 10 分钟，共 30 分钟）",
            SubItems = new List<string>
            {
                "1）体验开发组（杜旭东、刘晴）",
                "2）模型开发组（牛明珠、王玮、茹小龙）",
                "3）算力管理和资源调配组（周利明）"
            }
        },
        new AgendaItem
        {
            Title = "议程 3：其他事项沟通（5 分钟）"
        },
        new AgendaItem
        {
            Title = "议程 4：CMGE Copilot demo （杜旭东、刘晴）"
        }
    };

    // 会议决策
    public List<string> MeetingDecisions { get; set; } = new()
    {
        "决策 1：优化项目管理流程",
        "决策 2：增加开发资源"
    };

    // 会议纪要
    public string MeetingMinutes { get; set; } = "这是会议纪要的内容，记录了会议的主要讨论和决策。";

    private readonly IConfiguration _configuration;

    public MeetingsModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void OnGet()
    {
        // 从 MySQL 数据库加载会议人员信息并按部门分组
        string connStr = _configuration.GetConnectionString("IMMS");
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        string sql = "SELECT 部门, 中文姓名 FROM 人员信息 WHERE 部门 IN ('研发', '总经理')";
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            string department = reader.GetString("部门");
            string name = reader.GetString("中文姓名");

            if (!ParticipantsByDepartment.ContainsKey(department))
            {
                ParticipantsByDepartment[department] = new List<string>();
            }

            ParticipantsByDepartment[department].Add(name);
        }
    }

    public IActionResult OnPostSaveSelections([FromBody] SaveSelectionsData data)
    {
        if (data == null || (data.Locations.Count == 0 && data.Participants.Count == 0))
        {
            return BadRequest("未选择任何会议地点或人员");
        }

        try
        {
            // 保存数据到文件
            var filePath = Path.Combine(Path.GetTempPath(), "meeting_selections.json");
            var jsonData = JsonSerializer.Serialize(data);
            System.IO.File.WriteAllText(filePath, jsonData);

            return new JsonResult(new { success = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"保存失败：{ex.Message}");
            return StatusCode(500, "保存失败，请稍后再试！");
        }
    }

    public IActionResult OnPostToggleCompletion([FromBody] CompletionData data)
    {
        if (data == null || string.IsNullOrEmpty(data.Item))
        {
            return BadRequest("无效的议程条目");
        }

        string filePath = Path.Combine(Path.GetTempPath(), "agenda_completion_log.txt");

        if (data.Completed)
        {
            // 添加完成记录
            string logEntry = $"{data.Item}；完成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            System.IO.File.AppendAllLines(filePath, new[] { logEntry });
        }
        else
        {
            // 删除完成记录
            if (System.IO.File.Exists(filePath))
            {
                var lines = System.IO.File.ReadAllLines(filePath).ToList();
                lines.RemoveAll(line => line.StartsWith(data.Item));
                System.IO.File.WriteAllLines(filePath, lines);
            }
        }

        return new JsonResult(new { success = true });
    }

    public class SaveSelectionsData
    {
        public List<string> Locations { get; set; } = new();
        public List<string> Participants { get; set; } = new();
    }

    public class CompletionData
    {
        public string Item { get; set; } = string.Empty;
        public bool Completed { get; set; }
    }

    public class AgendaItem
    {
        public string Title { get; set; } = string.Empty;
        public List<string> SubItems { get; set; } = new();
        public List<AgendaItem> NestedItems { get; set; } = new();
    }
}