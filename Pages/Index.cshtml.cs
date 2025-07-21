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


}