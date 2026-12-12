using System.Drawing;

namespace ChickenEggSystem.UI
{
    internal static class AppIcon
    {
        private static readonly Icon LoginIcon =
            (Icon?)new System.ComponentModel.ComponentResourceManager(typeof(LoginForm))
                .GetObject("$this.Icon") ?? SystemIcons.Application;

        public static void Apply(Form form)
        {
            form.Icon = LoginIcon;
            form.BackColor = Color.LightPink;
        }
    }
}
