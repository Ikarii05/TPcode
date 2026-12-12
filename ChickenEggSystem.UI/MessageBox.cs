using System.Drawing;
using System.Windows.Forms;

namespace ChickenEggSystem.UI
{
    internal static class MessageBox
    {
        public static DialogResult Show(
            string? text,
            string? caption = "",
            MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None,
            MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            using Form dialog = new Form
            {
                Text = caption ?? string.Empty,
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                ShowInTaskbar = false,
                BackColor = Color.LightPink,
                MinimizeBox = false,
                MaximizeBox = false,
                AutoScaleMode = AutoScaleMode.Font
            };

            const int dialogWidth = 460;
            const int titleBarHeight = 38;
            const int margin = 20;
            const int buttonHeight = 34;
            const int buttonWidth = 92;
            const int buttonSpacing = 10;
            const int iconColumnWidth = 48;

            Panel titleBar = new Panel
            {
                BackColor = Color.LightPink,
                Location = Point.Empty,
                Size = new Size(dialogWidth, titleBarHeight)
            };
            Label title = new Label
            {
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(12, 0),
                Size = new Size(dialogWidth - 60, titleBarHeight),
                Text = caption ?? string.Empty,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Button closeButton = new Button
            {
                BackColor = Color.LightPink,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(dialogWidth - 38, 0),
                Size = new Size(38, titleBarHeight),
                Text = "X",
                UseVisualStyleBackColor = false
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Click += (_, _) => dialog.Close();
            titleBar.Controls.Add(title);
            titleBar.Controls.Add(closeButton);

            string messageText = text ?? string.Empty;
            Size measuredText = TextRenderer.MeasureText(
                messageText,
                SystemFonts.MessageBoxFont,
                new Size(dialogWidth - margin * 2 - iconColumnWidth, 0),
                TextFormatFlags.WordBreak | TextFormatFlags.ExpandTabs);
            int contentHeight = Math.Max(58, measuredText.Height + 12);
            Label message = new Label
            {
                AutoSize = false,
                BackColor = Color.LightPink,
                Font = SystemFonts.MessageBoxFont,
                Location = new Point(margin + iconColumnWidth, titleBarHeight + 14),
                Size = new Size(dialogWidth - margin * 2 - iconColumnWidth, contentHeight),
                Text = messageText,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label iconLabel = CreateIconLabel(icon);
            iconLabel.Location = new Point(margin, titleBarHeight + 14);
            iconLabel.Size = new Size(36, 36);

            Button[] dialogButtons = CreateButtons(buttons);
            int buttonRowWidth = dialogButtons.Length * buttonWidth +
                Math.Max(0, dialogButtons.Length - 1) * buttonSpacing;
            int buttonStartX = (dialogWidth - buttonRowWidth) / 2;
            int buttonsTop = titleBarHeight + 14 + contentHeight + 12;
            for (int i = 0; i < dialogButtons.Length; i++)
            {
                Button button = dialogButtons[i];
                button.Location = new Point(
                    buttonStartX + i * (buttonWidth + buttonSpacing),
                    buttonsTop);
                button.Size = new Size(buttonWidth, buttonHeight);
                dialog.Controls.Add(button);
            }

            dialog.ClientSize = new Size(
                dialogWidth,
                buttonsTop + buttonHeight + margin);
            dialog.Controls.Add(message);
            if (icon != MessageBoxIcon.None)
                dialog.Controls.Add(iconLabel);
            dialog.Controls.Add(titleBar);
            AppIcon.ApplyButtonHover(dialog);
            foreach (Button button in dialogButtons)
            {
                button.ForeColor = Color.Black;
                button.MouseEnter += (_, _) => button.ForeColor = Color.White;
                button.MouseLeave += (_, _) => button.ForeColor = Color.Black;
            }
            titleBar.BringToFront();

            int defaultButtonIndex = defaultButton switch
            {
                MessageBoxDefaultButton.Button2 => 1,
                MessageBoxDefaultButton.Button3 => 2,
                _ => 0
            };
            if (defaultButtonIndex < dialogButtons.Length)
                dialog.AcceptButton = dialogButtons[defaultButtonIndex];
            else if (dialogButtons.Length > 0)
                dialog.AcceptButton = dialogButtons[0];

            Button? cancelButton = Array.Find(dialogButtons, button =>
                button.DialogResult == DialogResult.Cancel ||
                button.DialogResult == DialogResult.No);
            if (cancelButton != null)
                dialog.CancelButton = cancelButton;

            Form? owner = Form.ActiveForm;
            Rectangle workingArea = owner != null && !owner.IsDisposed && owner.Visible
                ? Screen.FromControl(owner).WorkingArea
                : Screen.PrimaryScreen?.WorkingArea ?? SystemInformation.WorkingArea;
            Rectangle centerBounds = owner != null && !owner.IsDisposed && owner.Visible
                ? owner.Bounds
                : workingArea;
            int centeredX = centerBounds.Left + (centerBounds.Width - dialog.Width) / 2;
            int centeredY = centerBounds.Top + (centerBounds.Height - dialog.Height) / 2;
            dialog.Location = new Point(
                Math.Clamp(centeredX, workingArea.Left, workingArea.Right - dialog.Width),
                Math.Clamp(centeredY, workingArea.Top, workingArea.Bottom - dialog.Height));

            return owner != null && !owner.IsDisposed
                ? dialog.ShowDialog(owner)
                : dialog.ShowDialog();
        }

        private static Label CreateIconLabel(MessageBoxIcon icon)
        {
            (string symbol, Color color) = icon switch
            {
                MessageBoxIcon.Error or MessageBoxIcon.Hand or MessageBoxIcon.Stop => ("×", Color.Firebrick),
                MessageBoxIcon.Warning or MessageBoxIcon.Exclamation => ("!", Color.DarkOrange),
                MessageBoxIcon.Question => ("?", Color.DodgerBlue),
                MessageBoxIcon.Information or MessageBoxIcon.Asterisk => ("i", Color.DodgerBlue),
                _ => (string.Empty, Color.Transparent)
            };

            return new Label
            {
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                Text = symbol,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private static Button[] CreateButtons(MessageBoxButtons buttons)
        {
            (string text, DialogResult result)[] definitions = buttons switch
            {
                MessageBoxButtons.OKCancel => new[]
                {
                    ("OK", DialogResult.OK), ("Cancel", DialogResult.Cancel)
                },
                MessageBoxButtons.YesNo => new[]
                {
                    ("Yes", DialogResult.Yes), ("No", DialogResult.No)
                },
                MessageBoxButtons.YesNoCancel => new[]
                {
                    ("Yes", DialogResult.Yes), ("No", DialogResult.No),
                    ("Cancel", DialogResult.Cancel)
                },
                MessageBoxButtons.RetryCancel => new[]
                {
                    ("Retry", DialogResult.Retry), ("Cancel", DialogResult.Cancel)
                },
                MessageBoxButtons.AbortRetryIgnore => new[]
                {
                    ("Abort", DialogResult.Abort), ("Retry", DialogResult.Retry),
                    ("Ignore", DialogResult.Ignore)
                },
                _ => new[] { ("OK", DialogResult.OK) }
            };

            Button[] resultButtons = new Button[definitions.Length];
            for (int i = 0; i < definitions.Length; i++)
            {
                resultButtons[i] = new Button
                {
                    BackColor = Color.White,
                    DialogResult = definitions[i].result,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F),
                    Text = definitions[i].text,
                    UseVisualStyleBackColor = false
                };
                resultButtons[i].FlatAppearance.BorderColor = Color.HotPink;
            }

            return resultButtons;
        }
    }
}
