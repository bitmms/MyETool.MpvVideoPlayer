using System;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using MyETool.MpvVideoPlayer.Model;
using MyETool.MpvVideoPlayer.Util;
using TouchSocket.Core;
using TouchSocket.NamedPipe;
using TouchSocket.Sockets;

namespace MyETool.MpvVideoPlayer
{
  public partial class MainWindow : IDisposable
    {
        private Process _mpvProcess;
        private NamedPipeClient _client;
        private readonly string _url;
        private System.Windows.Threading.DispatcherTimer _timerOfDispatcherTimer = null;

        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public MainWindow(string url)
        {
            InitializeComponent();
            _url = url;
        }

        /// <summary>
        /// 窗口加载
        /// </summary>
        private async void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Disable();
                
                // 执行 cmd 命令，启动 mpv 程序
                _mpvProcess = Process.Start(new ProcessStartInfo
                {
                    FileName = @".\Static\Mpv\mpv.exe",
                    Arguments = $"--wid={PlayerPanel.Handle} \"{_url}\" --input-ipc-server=\\\\.\\pipe\\dm"
                });

                // 等待 MPV 自身 UI 线程初始化 1000 毫秒再往下继续执行
                bool isIdle = _mpvProcess?.WaitForInputIdle(1000) ?? false;
                if (!isIdle)
                {
                    // 播放异常
                    return;
                }

                // 连接
                _client = new NamedPipeClient();
                _client.Received = (client1, msg) =>
                {
                    var mes = msg.Memory.Span.ToString(Encoding.UTF8).Trim();
                    ReceiveMessage receiveMessage = JsonSerializer.Deserialize<ReceiveMessage>(mes, _options);
                    if (receiveMessage.request_id == null) return Task.CompletedTask;

                    // Console.WriteLine($"request_id: {receiveMessage.request_id}, error: {receiveMessage.error}, data: {PipeUtil.FormatTotalTime(receiveMessage.data)}");

                    if (receiveMessage.request_id == (int)MpvIpcMessageIdEnum.GetTotalDuration)
                    {
                        Time2Text.UiUpdate(() => { Time2Text.Text = $"{CommonUtil.FormatTotalTime(receiveMessage.data)}"; });

                        VideoSlider.UiUpdate(() =>
                        {
                            VideoSlider.Maximum = (int)Math.Round(receiveMessage.data ?? 0);
                            Enable();
                        });
                    }
                    else if (receiveMessage.request_id == (int)MpvIpcMessageIdEnum.GetCurrentPos)
                    {
                        Time1Text.UiUpdate(() => { Time1Text.Text = $"{CommonUtil.FormatTotalTime(receiveMessage.data)}"; });
                    }
                    else if (receiveMessage.request_id == (int)MpvIpcMessageIdEnum.Play)
                    {
                        PlayVideoButton.UiUpdate(() => { PlayVideoButton.Visibility = Visibility.Collapsed; });
                        PauseVideoButton.UiUpdate(() => { PauseVideoButton.Visibility = Visibility.Visible; });
                    }
                    else if (receiveMessage.request_id == (int)MpvIpcMessageIdEnum.Pause)
                    {
                        PlayVideoButton.UiUpdate(() => { PlayVideoButton.Visibility = Visibility.Visible; });
                        PauseVideoButton.UiUpdate(() => { PauseVideoButton.Visibility = Visibility.Collapsed; });
                    }
                    else if (receiveMessage.request_id == (int)MpvIpcMessageIdEnum.GetCurrentPosNow)
                    {
                        Time1Text.UiUpdate(() => { Time1Text.Text = $"{CommonUtil.FormatTotalTime(receiveMessage.data)}"; });

                        VideoSlider.UiUpdate(() =>
                        {
                            VideoSlider.Minimum = (int)Math.Round(receiveMessage.data ?? 0);
                            Enable();
                        });
                    }

                    return Task.CompletedTask;
                };
                TouchSocketConfig config = new TouchSocketConfig();
                config.SetPipeName("dm");
                config.SetPipeServerName(".");
                config.ConfigurePlugins(a => { a.UseReconnection<NamedPipeClient>(); });
                await _client.SetupAsync(config);
                await _client.ConnectAsync();

                // 获取参数
                await _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Play, "set_property", "pause", true) + Environment.NewLine);
                await _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Play, "set_property", "pause", true) + Environment.NewLine);
                await _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Play, "set_property", "pause", true) + Environment.NewLine);
                await _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.GetCurrentPosNow,  "get_property", "time-pos") + Environment.NewLine);

                // 定时器
                _timerOfDispatcherTimer = new System.Windows.Threading.DispatcherTimer();
                _timerOfDispatcherTimer.Tick += (sender11, e11) =>
                {
                    _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.GetCurrentPos, "get_property", "time-pos") + Environment.NewLine);
                    _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.GetTotalDuration, "get_property", "duration") + Environment.NewLine);
                };
                _timerOfDispatcherTimer.Interval = TimeSpan.FromMilliseconds(100);
                _timerOfDispatcherTimer.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // ----------------------------------------------------------------------------

        #region 倍数

        /// <summary>
        /// 0.5倍速
        /// </summary>
        private void ButtonBase_OnClick3(object sender, RoutedEventArgs e)
        {
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Speed05, "set_property", "speed", 0.5) + Environment.NewLine);
        }

        /// <summary>
        /// 1.0倍速
        /// </summary>
        private void ButtonBase_OnClick4(object sender, RoutedEventArgs e)
        {
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Speed10, "set_property", "speed", 1.0) + Environment.NewLine);
        }

        /// <summary>
        /// 1.5倍速
        /// </summary>
        private void ButtonBase_OnClick5(object sender, RoutedEventArgs e)
        {
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Speed15, "set_property", "speed", 1.5) + Environment.NewLine);
        }

        /// <summary>
        /// 2.0倍速
        /// </summary>
        private void ButtonBase_OnClick6(object sender, RoutedEventArgs e)
        {
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Speed20, "set_property", "speed", 2.0) + Environment.NewLine);
        }

        #endregion

        #region 释放资源

        public void Dispose()
        {
            _mpvProcess?.Dispose();
            _client?.Dispose();
            PlayerPanel?.Dispose();
            if (_timerOfDispatcherTimer != null)
            {
                _timerOfDispatcherTimer.Stop();
                _timerOfDispatcherTimer = null;
            }

            _client = null;
            _mpvProcess = null;
        }

        #endregion

        #region 播放按钮

        /// <summary>
        /// 回退 10 s
        /// </summary>
       private void ClickToJumpPreVideo(object sender, RoutedEventArgs e)
        {
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.SeekBack10, "seek", -10, "relative") + Environment.NewLine);
        }

        /// <summary>
        /// 播放按钮
        /// </summary>
        private void ClickToPlayVideo(object sender, RoutedEventArgs e)
        {
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Play, "set_property", "pause", false) + Environment.NewLine);
        }
        
        /// <summary>
        /// 暂停按钮
        /// </summary>
        private void ClickToPauseVideo(object sender, RoutedEventArgs e)
        {
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.Pause, "set_property", "pause", true) + Environment.NewLine);
        }

        /// <summary>
        /// 前进 10 s
        /// </summary>
        private void ClickToJumpNextVideo(object sender, RoutedEventArgs e)
        {
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.SeekBack10, "seek", 10, "relative") + Environment.NewLine);
        }

        /// <summary>
        /// 绝对跳转
        /// </summary>
        private void ClickToJumpAbs(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            int value = (int)VideoSlider.Value;
            _client.SendAsync(CommonUtil.GetPipeSendJsonMessage(MpvIpcMessageIdEnum.SeekAbs5Min, "seek", value, "absolute") + Environment.NewLine);
        }
    
        #endregion

        #region 视频控件是否加载完成

        private void Disable()
        {
            VideoSlider.IsEnabled = false;
            JumpPreVideoButton.IsEnabled = false;
            PlayVideoButton.IsEnabled = false;
            PauseVideoButton.IsEnabled = false;
            JumpNextVideoButton.IsEnabled = false;
        }

        private void Enable()
        {
            VideoSlider.IsEnabled = true;
            JumpPreVideoButton.IsEnabled = true;
            PlayVideoButton.IsEnabled = true;
            PauseVideoButton.IsEnabled = true;
            JumpNextVideoButton.IsEnabled = true;
        }

        #endregion
    }
}