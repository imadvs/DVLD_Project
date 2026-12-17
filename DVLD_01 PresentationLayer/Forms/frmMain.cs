using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Forms
{
    public partial class frmMain : Form
    {
        private static readonly Color DarkBackground = Color.FromArgb(32, 32, 32);
        private static readonly Color DarkButtonBackground = Color.FromArgb(45, 45, 48);

        // DWMWA_USE_IMMERSIVE_DARK_MODE: 20 on Windows 11, 19 on older Windows 10 builds.
        private const int DwmUseImmersiveDarkMode = 20;
        private const int DwmUseImmersiveDarkModeLegacy = 19;

        public frmMain()
        {
            InitializeComponent();
            ApplyDarkTheme(this);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            EnableDarkTitleBar();
        }

        private void EnableDarkTitleBar()
        {
            if (!OperatingSystem.IsWindows())
                return;

            int preference = 1;
            if (DwmSetWindowAttribute(Handle, DwmUseImmersiveDarkMode, ref preference, sizeof(int)) != 0)
                DwmSetWindowAttribute(Handle, DwmUseImmersiveDarkModeLegacy, ref preference, sizeof(int));
        }

        private static void ApplyDarkTheme(Control control)
        {
            control.BackColor = control is Button ? DarkButtonBackground : DarkBackground;
            control.ForeColor = Color.White;

            foreach (Control child in control.Controls)
                ApplyDarkTheme(child);
        }

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}