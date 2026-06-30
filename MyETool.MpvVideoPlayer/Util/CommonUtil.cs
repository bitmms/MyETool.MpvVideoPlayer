using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows.Threading;
using MyETool.MpvVideoPlayer.Model;

namespace MyETool.MpvVideoPlayer.Util
{
    public static class CommonUtil
    {
        public static string GetPipeSendJsonMessage(MpvIpcMessageIdEnum mpvIpcMessageIdEnum, params object[] obj)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>()
            {
                { "request_id", (int)mpvIpcMessageIdEnum },
                { "command", obj }
            };
            return JsonSerializer.Serialize(dict);
        }

        public static string FormatTotalTime(double? data)
        {
            if (data == null) return "00:00:00";
            int totalSecond = (int)Math.Round(data.Value); // 小数秒四舍五入取整
            int hour = totalSecond / 3600;
            int minute = totalSecond % 3600 / 60;
            int second = totalSecond % 3600 % 60;
            return $"{hour:D2}:{minute:D2}:{second:D2}";
        }
        
        public static void UiUpdate(this DispatcherObject element, Action action)
        {
            if (!element.Dispatcher.CheckAccess())
            {
                element.Dispatcher.Invoke(action);
            }
            else
            {
                action();
            }
        }
    }
}