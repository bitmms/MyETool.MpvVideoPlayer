namespace MyETool.MpvVideoPlayer.Model
{
    public enum MpvIpcMessageIdEnum
    {
        /// <summary>后退10秒</summary>
        SeekBack10 = 1001,

        /// <summary>播放</summary>
        Play = 1002,

        /// <summary>暂停</summary>
        Pause = 1003,

        /// <summary>前进10秒</summary>
        SeekForward10 = 1004,

        /// <summary>0.5倍速</summary>
        Speed05 = 1005,

        /// <summary>1.0倍速</summary>
        Speed10 = 1006,

        /// <summary>1.5倍速</summary>
        Speed15 = 1007,

        /// <summary>2.0倍速</summary>
        Speed20 = 1008,

        /// <summary>绝对跳转5分钟</summary>
        SeekAbs5Min = 1009,

        /// <summary>获取视频总时长 duration</summary>
        GetTotalDuration = 1010,

        /// <summary>获取当前播放进度 time-pos</summary>
        GetCurrentPos = 1011,
        GetCurrentPosNow = 1012
    }
}