using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace EverythingToolbar.Platform.Shell
{
    // Windows SDK COM contracts. Architecture references and reuse assessment:
    // docs/Research/preview-host-2026-11-05.md. No handler DLL is loaded in-process.
    public static class PreviewHandlerInterop
    {
        internal static readonly Guid HandlerId = new("8895b1c6-b41f-4c1c-a562-0d564250836f");

        [StructLayout(LayoutKind.Sequential)]
        internal struct Rect
        {
            public int Left,
                Top,
                Right,
                Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Message
        {
            public IntPtr Hwnd;
            public uint Id;
            public UIntPtr WParam;
            public IntPtr LParam;
            public uint Time;
            public int X,
                Y;
            public uint Private;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct FrameInfo
        {
            public IntPtr AcceleratorTable;
            public uint AcceleratorCount;
        }

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        internal static extern int AssocQueryString(
            uint flags,
            uint str,
            string association,
            string extra,
            StringBuilder output,
            ref uint length
        );

        [DllImport("ole32.dll", PreserveSig = true)]
        internal static extern int CoCreateInstance(
            in Guid clsid,
            IntPtr outer,
            uint context,
            in Guid iid,
            [MarshalAs(UnmanagedType.IUnknown)] out object instance
        );

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        internal static extern int SHCreateStreamOnFileEx(
            string path,
            uint mode,
            uint attributes,
            [MarshalAs(UnmanagedType.Bool)] bool create,
            IntPtr template,
            out IStream stream
        );

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        internal static extern int SHCreateItemFromParsingName(
            string path,
            IntPtr bindContext,
            in Guid iid,
            [MarshalAs(UnmanagedType.IUnknown)] out object item
        );

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern IntPtr CreateWindowEx(
            uint exStyle,
            string className,
            string? name,
            uint style,
            int x,
            int y,
            int width,
            int height,
            IntPtr parent,
            IntPtr menu,
            IntPtr instance,
            IntPtr parameter
        );

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool DestroyWindow(IntPtr window);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetClientRect(IntPtr window, out Rect rect);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ShowWindow(IntPtr window, int command);
    }

    [ComImport, Guid("8895b1c6-b41f-4c1c-a562-0d564250836f"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IRegisteredPreviewHandler
    {
        void SetWindow(IntPtr window, in PreviewHandlerInterop.Rect rect);
        void SetRect(in PreviewHandlerInterop.Rect rect);
        void DoPreview();
        void Unload();
        void SetFocus();
        void QueryFocus(out IntPtr window);

        [PreserveSig]
        int TranslateAccelerator(ref PreviewHandlerInterop.Message message);
    }

    [ComImport, Guid("b824b49d-22ac-4161-ac8a-9916e8fa3f7f"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IPreviewInitializeWithStream
    {
        void Initialize(IStream stream, uint mode);
    }

    [ComImport, Guid("b7d14566-0509-4cce-a71f-0a554233bd9b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IPreviewInitializeWithFile
    {
        void Initialize([MarshalAs(UnmanagedType.LPWStr)] string path, uint mode);
    }

    [ComImport, Guid("7f73be3f-fb79-493c-a6c7-7ee14e245841"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IPreviewInitializeWithItem
    {
        void Initialize([MarshalAs(UnmanagedType.IUnknown)] object item, uint mode);
    }

    [ComImport, Guid("fc4801a3-2ba9-11cf-a229-00aa003d7352"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IPreviewObjectWithSite
    {
        void SetSite([MarshalAs(UnmanagedType.IUnknown)] object? site);
        void GetSite(in Guid iid, out IntPtr site);
    }

    [
        ComVisible(true),
        Guid("fec87aaf-35f9-447a-adb7-20234491401a"),
        InterfaceType(ComInterfaceType.InterfaceIsIUnknown)
    ]
    public interface IPreviewHostFrame
    {
        [PreserveSig]
        int GetWindowContext(out PreviewHandlerInterop.FrameInfo info);

        [PreserveSig]
        int TranslateAccelerator(ref PreviewHandlerInterop.Message message);
    }

    [ComVisible(true), ClassInterface(ClassInterfaceType.None)]
    public sealed class PreviewHostFrame : IPreviewHostFrame
    {
        public int GetWindowContext(out PreviewHandlerInterop.FrameInfo info)
        {
            info = default;
            return 0;
        }

        // No application accelerator table is exposed to third-party handlers.
        public int TranslateAccelerator(ref PreviewHandlerInterop.Message message) => 1; // S_FALSE
    }
}
