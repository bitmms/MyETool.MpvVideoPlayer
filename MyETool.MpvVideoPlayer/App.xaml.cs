using System.Windows;

namespace MyETool.MpvVideoPlayer
{
    public partial class App
    {
        private void App_OnStartup(object sender, StartupEventArgs e)
        {
            string videoUrl1 = "C:\\Users\\17597\\Videos\\视频合集\\aaa.mp4";
            // videoUrl1 = "http://192.168.1.94:2333/playVideo?name=";
            // videoUrl1 += "http://192.168.1.94:2333/playVideo?name=/storage/emulated/0/Android/data/com.dm/files/Movies/监控录像/达名录像_2026_06_30_10_26_09.mp4";
            new MainWindow(videoUrl1).ShowDialog();
        }
    }
}