using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Graph;
public class UserSettingsModel : PageModel
{
    private readonly IConfiguration _configuration;
    
    [BindProperty]
    public UserProfile UserProfile { get; set; } = new();

    public UserSettingsModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void OnGet()
    {
        // 获取当前用户信息
        UserProfile.MachineUser = User.Identity?.Name ?? string.Empty;
        
        // 从配置或数据库加载其他信息
        var section = _configuration.GetSection("UserProfile");
        UserProfile.FullName = section["FullName"] ?? string.Empty;
        UserProfile.NickName = section["NickName"] ?? string.Empty;
        UserProfile.PhoneNumber = section["PhoneNumber"] ?? string.Empty;
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // 保存到 Session
        HttpContext.Session.SetString("FullName", UserProfile.FullName ?? "");
        HttpContext.Session.SetString("NickName", UserProfile.NickName ?? "");
        HttpContext.Session.SetString("PhoneNumber", UserProfile.PhoneNumber ?? "");

        return RedirectToPage();
    }
}