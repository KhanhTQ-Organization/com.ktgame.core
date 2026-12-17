using System.Reflection;
using System.Runtime.CompilerServices;

[assembly: AssemblyTitle("com.ktgame.core")]
[assembly: AssemblyProduct("com.ktgame.core")]

// 3 enum ads đã chuyển sang com.ktgame.ads.core; forward để dữ liệu Odin cũ vẫn đọc được
[assembly: TypeForwardedTo(typeof(com.ktgame.core.IAAFormatType))]
[assembly: TypeForwardedTo(typeof(com.ktgame.core.IAAMediationFlag))]
[assembly: TypeForwardedTo(typeof(com.ktgame.core.AnalyticsProvider))]
