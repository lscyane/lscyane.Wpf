using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace lscyane.Wpf.Utils;


/// <summary>
/// ウィンドウの画面上の位置に関する機能を提供します。
/// </summary>
/// <remarks>静的メンバーのみを公開するユーティリティ型です。</remarks>
public static class WindowScreenPosition
{
    private const int MonitorDefaultToNearest = 2;

    private const uint SwpNoSize = 0x0001;

    private const int SwpNoZOrder = 0x0004;

    private const uint SwpNoActivate = 0x0010;


    /// <summary>
    /// ウインドウ全体が１つのモニターの表示領域に収まるように移動します。
    /// </summary>
    /// <param name="window">位置とサイズの復元が完了した通常状態のウインドウ</param>
    /// <returns>ウインドウを移動した場合は <see langword="true"/> </returns>
    /// <remarks>
    /// サイズが確定した後、例えば <see cref="Window.Loaded"/> で UI スレッドから呼び出します。
    /// ウインドウとの重なりが最も大きいモニターを選択し、重なりが無い場合は最も近いモニターを選択します。
    /// タスクバーを含むモニター全体を表示領域とし、複数のモニターにまたがる場合も、１つのモニターに収まるように移動します。
    /// ウインドウがモニターより大きい場合は、その軸はモニターの左端または上端に合わせます。
    /// 位置とモニターの比較には同じ Win32 座標系を使用し、サイズや Z 順序を指定せずに移動します。
    /// 移動による DPI の変更や、その後のサイズ変更には必要に応じて再度呼び出してください。
    /// </remarks>
    /// <example>
    /// <code>
    /// window.Loaded += (s, e) => WindowScreenPosition.EnsureOnScreen(window);
    /// </code>
    /// </example>
    public static bool EnsureOnScreen (Window window)
    {
        return EnsureOnScreen(window, false);
    }


    /// <summary>
    /// ウインドウ全体が１つのモニターの表示領域に収まるように移動します。
    /// </summary>
    /// <param name="window">位置とサイズの復元が完了した通常状態のウインドウ</param>
    /// <param name="useWorkArea">
    /// <see langword="true"/> の場合はタスクバー等を除く作業領域を使用し、
    /// <see langword="false"/> の場合はモニター全体の表示領域を使用します。
    /// </param>
    /// <returns>ウインドウを移動した場合は <see langword="true"/> </returns>
    public static bool EnsureOnScreen(Window window, bool useWorkArea)
    {
        ArgumentNullException.ThrowIfNull(window);
        window.Dispatcher.VerifyAccess();

        IntPtr handle = new WindowInteropHelper(window).Handle;
        if (!window.IsLoaded || handle == IntPtr.Zero || window.WindowState != WindowState.Normal)
        {
            // ウィンドウがロードされていないか、ハンドルが取得できません。
            throw new InvalidOperationException("The window must be loaded and in its normal state.");
        }

        if (!GetWindowRect(handle, out NativeRect bounds))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        if (bounds.Right <= bounds.Left || bounds.Bottom <= bounds.Top)
        {
            // ウィンドウの位置とサイズが不正
            throw new InvalidOperationException("The window must have a non-zero size.");
        }

        IntPtr monitor = MonitorFromRect(ref bounds, MonitorDefaultToNearest);
        if (monitor == IntPtr.Zero)
        {
            throw new InvalidOperationException("No display monitor is available for the window.");
        }

        MonitorInfo info = new MonitorInfo { Size = (uint)Marshal.SizeOf<MonitorInfo>() };
        if (!GetMonitorInfo(monitor, ref info))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        NativeRect area = useWorkArea ? info.Work : info.Monitor;
        if (area.Right <= area.Left || area.Bottom <= area.Top)
        {
            // モニターの表示領域が不正
            throw new InvalidOperationException("The selected display area is empty.");
        }

        int left = CalculateAxisPosition(bounds.Left, bounds.Left, bounds.Right, area.Left, area.Right);
        int top = CalculateAxisPosition(bounds.Top, bounds.Top, bounds.Bottom, area.Top, area.Bottom);

        if (left == bounds.Left && top == bounds.Top)
        {
            return false;
        }

        if (!SetWindowPos(handle, IntPtr.Zero, left, top, 0, 0, SwpNoSize | SwpNoZOrder | SwpNoActivate))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        return true;
    }


    internal static int CalculateAxisPosition(int position, int windowStart, int windowEnd, int areaStart, int areaEnd)
    {
        long windowSize = (long)windowEnd - windowStart;
        long areaSize = (long)areaEnd - areaStart;
        if (windowSize >= areaSize)
        {
            return areaStart;
        }

        long maximumPosition = (long)areaEnd - windowSize;
        return (int)Math.Clamp((long)position, areaStart, maximumPosition);
    }


    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }


    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public uint Size;
        public NativeRect Monitor;
        public NativeRect Work;
        public uint Flags;
    }


    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetWindowRect(IntPtr hWnd, out NativeRect rect);


    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr MonitorFromRect([In] ref NativeRect rect, uint flags);


    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);


    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
}
