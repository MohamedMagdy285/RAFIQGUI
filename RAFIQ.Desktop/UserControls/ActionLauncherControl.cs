using RAFIQ.Desktop.Theme;

namespace RAFIQ.Desktop.UserControls;

public class ActionLauncherControl : UserControl
{
    public ActionLauncherControl(
        string title,
        string description,
        string buttonText,
        Action<Form?> openAction)
    {
        Dock = DockStyle.Fill;
        BackColor = RafiqTheme.Surface;

        var container = RafiqTheme.CreateCardPanel(RafiqTheme.SurfaceSubtle, RafiqTheme.CardRadius, shadow: 2);
        container.Size = new Size(540, 236);
        container.Anchor = AnchorStyles.None;
        container.Padding = new Padding(28, 24, 28, 24);

        var lblTitle = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 38,
            BackColor = RafiqTheme.SurfaceSubtle,
            Font = RafiqTheme.PageTitleFont,
            ForeColor = RafiqTheme.TextPrimary,
            Text = title,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblDesc = new AntdUI.Label
        {
            Dock = DockStyle.Top,
            Height = 80,
            BackColor = RafiqTheme.SurfaceSubtle,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = description,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var btnOpen = new AntdUI.Button
        {
            Font = RafiqTheme.BodyBoldFont,
            Radius = RafiqTheme.ControlRadius,
            Size = new Size(240, 40),
            Location = new Point(150, 158),
            Text = buttonText,
            Cursor = Cursors.Hand,
            Type = AntdUI.TTypeMini.Primary
        };
        btnOpen.Click += (_, _) => openAction(FindForm());

        container.Controls.Add(btnOpen);
        container.Controls.Add(lblDesc);
        container.Controls.Add(lblTitle);

        Controls.Add(container);
        Resize += (_, _) => CenterContainer(container);
        CenterContainer(container);
    }

    private void CenterContainer(Control container)
    {
        container.Location = new Point(
            Math.Max(0, (Width - container.Width) / 2),
            Math.Max(0, (Height - container.Height) / 2));
    }
}
