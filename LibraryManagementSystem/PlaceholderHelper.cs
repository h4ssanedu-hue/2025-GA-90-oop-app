using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public static class PlaceholderHelper
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        public static void Set(TextBox tb, string text)
        {
            SendMessage(tb.Handle, EM_SETCUEBANNER, 1, text);
        }
    }
}