using System;
using Avalonia;
using Avalonia.ReactiveUI;
using LineShell.Render; // Render 프로젝트의 App을 쓰기 위해 참조

namespace LineShell.Main;

class Program
{
    // 프로그램의 진짜 시작점!
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // 아발로니아 앱 세팅 (Render 프로젝트에 있는 App 클래스를 빌드함)
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<LineShell.Render.App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
}