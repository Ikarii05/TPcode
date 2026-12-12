using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ChickenEggSystem.UI
{
    internal static class AppIcon
    {
        private const int TitleBarHeight = 36;
        private const int WmNcLButtonDown = 0xA1;
        private const int HtCaption = 0x2;
        private const string TitleBarMarker = "AppCustomTitleBar";

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int message, IntPtr wParam, IntPtr lParam);

        private static readonly Icon LoginIcon =
            (Icon?)new System.ComponentModel.ComponentResourceManager(typeof(LoginForm))
                .GetObject("$this.Icon") ?? SystemIcons.Application;
        private static readonly ConditionalWeakTable<Button, object> HoverConfiguredButtons = new();
        private static readonly ConditionalWeakTable<Control, object> HoverWatchedControls = new();

        public static void Apply(Form form)
        {
            form.Icon = LoginIcon;
            form.BackColor = Color.LightPink;
            bool preserveSpecialFormColors = form is LoginForm or RegistrationForm or RegisterForm;
            ApplyButtonHover(form, preserveSpecialFormColors);

            if (form.Controls[TitleBarMarker] != null ||
                form.Controls["panelTitleBar"] != null)
            {
                return;
            }

            Size originalClientSize = form.ClientSize;
            Control[] existingControls = new Control[form.Controls.Count];
            form.Controls.CopyTo(existingControls, 0);

            Panel contentPanel = new Panel
            {
                Name = "AppFormContent",
                Location = new Point(0, TitleBarHeight),
                Size = originalClientSize,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                    AnchorStyles.Left | AnchorStyles.Right,
                BackColor = form.BackColor,
                BackgroundImage = form.BackgroundImage,
                BackgroundImageLayout = form.BackgroundImageLayout
            };
            foreach (Control control in existingControls)
            {
                form.Controls.Remove(control);
                contentPanel.Controls.Add(control);
            }

            Panel titleBar = new Panel
            {
                Name = TitleBarMarker,
                Location = Point.Empty,
                Size = new Size(originalClientSize.Width, TitleBarHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.LightPink
            };

            PictureBox titleIcon = new PictureBox
            {
                BackColor = Color.Transparent,
                Image = form.Icon?.ToBitmap(),
                Location = new Point(10, 9),
                Size = new Size(18, 18),
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            Label title = new Label
            {
                AutoEllipsis = true,
                AutoSize = false,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(34, 0),
                Size = new Size(Math.Max(100, originalClientSize.Width - 172), TitleBarHeight),
                Text = form.Text,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Button minimizeButton = CreateTitleBarButton("—", "Minimize", 0);
            Button maximizeButton = CreateTitleBarButton("□", "Maximize or restore", 1);
            Button closeButton = CreateTitleBarButton("X", "Close", 2);

            minimizeButton.Click += (_, _) => form.WindowState = FormWindowState.Minimized;
            maximizeButton.Click += (_, _) =>
            {
                form.WindowState = form.WindowState == FormWindowState.Maximized
                    ? FormWindowState.Normal
                    : FormWindowState.Maximized;
                UpdateMaximizeButton(form, maximizeButton);
            };
            closeButton.Click += (_, _) => form.Close();
            form.Resize += (_, _) => UpdateMaximizeButton(form, maximizeButton);
            titleBar.MouseDown += (_, e) => DragForm(form, e);
            title.MouseDown += (_, e) => DragForm(form, e);
            titleIcon.MouseDown += (_, e) => DragForm(form, e);
            if (titleIcon.Image is Image titleIconImage)
                form.Disposed += (_, _) => titleIconImage.Dispose();

            titleBar.Controls.Add(titleIcon);
            titleBar.Controls.Add(title);
            titleBar.Controls.Add(minimizeButton);
            titleBar.Controls.Add(maximizeButton);
            titleBar.Controls.Add(closeButton);
            form.Controls.Add(contentPanel);
            form.Controls.Add(titleBar);
            ApplyButtonHover(titleBar, preserveSpecialFormColors);
            titleBar.BringToFront();

            form.FormBorderStyle = FormBorderStyle.None;
            form.ClientSize = new Size(
                originalClientSize.Width,
                originalClientSize.Height + TitleBarHeight);
            UpdateMaximizeButton(form, maximizeButton);
        }

        public static void ApplyButtonDesignerDefaults(Control control)
        {
            bool preserveSpecialFormColors = control is LoginForm or RegistrationForm or RegisterForm;
            ApplyButtonDesignerDefaults(control, preserveSpecialFormColors);
        }

        private static void ApplyButtonDesignerDefaults(Control control, bool preserveSpecialFormColors)
        {
            if (control is Button button &&
                button.Name is not "btnMinimizeWindow" and
                    not "btnMaximizeRestoreWindow" and
                    not "btnCloseWindow")
            {
                bool isLavenderButton = button.BackColor == Color.Lavender;
                if (!preserveSpecialFormColors)
                    button.ForeColor = Color.Black;
                else if (isLavenderButton)
                    button.ForeColor = Color.Black;
                else if (button.ForeColor == Color.Black || button.ForeColor == SystemColors.ControlText)
                    button.ForeColor = Color.White;
                button.UseVisualStyleBackColor = false;
            }

            foreach (Control child in control.Controls)
                ApplyButtonDesignerDefaults(child, preserveSpecialFormColors);
        }

        public static void ApplyButtonHover(Control control, bool preserveSpecialFormColors = false)
        {
            if (control is Button button)
            {
                if (!HoverConfiguredButtons.TryGetValue(button, out _))
                {
                    Color originalBackColor = button.BackColor;
                    bool isLavenderButton = originalBackColor == Color.Lavender;
                    Color originalForeColor = preserveSpecialFormColors
                        ? isLavenderButton
                            ? Color.Black
                            : button.ForeColor == Color.Black || button.ForeColor == SystemColors.ControlText
                                ? Color.White
                                : button.ForeColor
                        : Color.Black;
                    Color hoverBackColor = isLavenderButton
                        ? Color.LightPink
                        : Color.Lavender;
                    Color hoverForeColor = preserveSpecialFormColors
                        ? isLavenderButton ? Color.White : Color.Black
                        : Color.Black;
                    button.UseVisualStyleBackColor = false;
                    button.ForeColor = originalForeColor;
                    button.MouseEnter += (_, _) =>
                    {
                        button.BackColor = hoverBackColor;
                        button.ForeColor = hoverForeColor;
                    };
                    button.MouseLeave += (_, _) =>
                    {
                        button.BackColor = originalBackColor;
                        button.ForeColor = originalForeColor;
                    };
                    HoverConfiguredButtons.Add(button, new object());
                }
            }

            if (!HoverWatchedControls.TryGetValue(control, out _))
            {
                HoverWatchedControls.Add(control, new object());
                control.ControlAdded += (_, e) =>
                {
                    if (e.Control != null)
                        ApplyButtonHover(e.Control, preserveSpecialFormColors);
                };
            }

            foreach (Control child in control.Controls)
                ApplyButtonHover(child, preserveSpecialFormColors);
        }

        private static Button CreateTitleBarButton(string text, string accessibleName, int positionFromLeft)
        {
            Button button = new Button
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.LightPink,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Black,
                Size = new Size(42, TitleBarHeight),
                Text = text,
                UseVisualStyleBackColor = false,
                AccessibleName = accessibleName
            };
            button.FlatAppearance.BorderSize = 0;
            button.ParentChanged += (_, _) =>
            {
                if (button.Parent != null)
                {
                    button.Left = button.Parent.ClientSize.Width -
                        42 * (3 - positionFromLeft);
                }
            };
            return button;
        }

        private static void UpdateMaximizeButton(Form form, Button maximizeButton)
        {
            maximizeButton.Text = form.WindowState == FormWindowState.Maximized
                ? "❐"
                : "□";
        }

        private static void DragForm(Form form, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || form.WindowState == FormWindowState.Maximized)
                return;

            ReleaseCapture();
            SendMessage(form.Handle, WmNcLButtonDown, new IntPtr(HtCaption), IntPtr.Zero);
        }

    }
}
