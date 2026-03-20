using Microsoft.Extensions.Hosting;

namespace TalkToMeGoose.App;

internal static class AppHost
{
    public static IHost Instance { get; set; } = null!;
}
