using BakeryOrderControl.WinForms.Forms;
using BakeryOrderControl.WinForms.Services;

namespace BakeryOrderControl.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        System.Windows.Forms.Application.EnableVisualStyles();
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

        // The API address can be changed with the BAKERY_API_URL environment variable.
        var url = Environment.GetEnvironmentVariable("BAKERY_API_URL") ?? "http://localhost:5080/";
        System.Windows.Forms.Application.Run(new MainForm(new ApiClient(url)));
    }
}
