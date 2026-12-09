namespace RAFIQ.Desktop.Theme;

/// <summary>
/// Centralized visual design tokens and styling helpers for RAFIQ Desktop (built on AntdUI, Apache-2.0).
/// </summary>
public static class RafiqTheme
{
    // Brand & Accent Colors
    public static readonly Color Primary = Color.FromArgb(30, 64, 175);         // #1E40AF
    public static readonly Color PrimaryActive = Color.FromArgb(37, 99, 235);   // #2563EB
    public static readonly Color PrimarySoft = Color.FromArgb(239, 246, 255);   // #EFF6FF

    // Role & Semantic Colors
    public static readonly Color AdminBlue = Primary;                           // Primary Blue
    public static readonly Color InstructorPurple = Color.FromArgb(124, 58, 237); // #7C3AED
    public static readonly Color StudentGreen = Color.FromArgb(5, 150, 105);      // #059669
    public static readonly Color RestrictedOrange = Color.FromArgb(217, 119, 6);  // #D97706
    public static readonly Color ErrorRed = Color.FromArgb(220, 38, 38);          // #DC2626

    // Surfaces & Borders
    public static readonly Color Canvas = Color.FromArgb(248, 250, 252);        // #F8FAFC
    public static readonly Color Surface = Color.White;                         // #FFFFFF
    public static readonly Color SurfaceSubtle = Color.FromArgb(241, 245, 249); // #F1F5F9
    public static readonly Color SurfaceAltRow = Color.FromArgb(250, 251, 253); // #FAFBFD
    public static readonly Color Border = Color.FromArgb(226, 232, 240);        // #E2E8F0

    // Sidebar Colors
    public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);        // #0F172A
    public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);     // #1E293B
    public static readonly Color SidebarGroupText = Color.FromArgb(148, 163, 184); // #94A3B8
    public static readonly Color SidebarText = Color.FromArgb(226, 232, 240);   // #E2E8F0

    // Typography Colors
    public static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);      // #1E293B
    public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139); // #64748B
    public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);     // #94A3B8

    // Radius & Spacing
    public const int CardRadius = 8;
    public const int ControlRadius = 6;

    // Typography
    public static Font BrandFont { get; } = new("Segoe UI", 15.5F, FontStyle.Bold);
    public static Font PageTitleFont { get; } = new("Segoe UI", 17.5F, FontStyle.Bold);
    public static Font SectionTitleFont { get; } = new("Segoe UI", 11F, FontStyle.Bold);
    public static Font KpiTitleFont { get; } = new("Segoe UI", 7.75F, FontStyle.Bold);
    public static Font KpiValueFont { get; } = new("Segoe UI", 17.5F, FontStyle.Bold);
    public static Font BodyFont { get; } = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static Font BodyBoldFont { get; } = new("Segoe UI", 9.5F, FontStyle.Bold);
    public static Font SubtitleFont { get; } = new("Segoe UI", 9.75F, FontStyle.Regular);
    public static Font CaptionFont { get; } = new("Segoe UI", 8.25F, FontStyle.Bold);

    public static AntdUI.Panel CreateCardPanel(Color? backColor = null, int radius = CardRadius, int shadow = 0)
    {
        return new AntdUI.Panel
        {
            Back = backColor ?? Surface,
            BorderColor = Border,
            BorderWidth = 1F,
            Radius = radius,
            Shadow = shadow
        };
    }

    public static void StyleDataGridView(DataGridView grid)
    {
        ArgumentNullException.ThrowIfNull(grid);

        grid.EnableHeadersVisualStyles = false;
        grid.BorderStyle = BorderStyle.None;
        grid.BackgroundColor = Surface;
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 40;
        grid.RowTemplate.Height = 38;
        grid.RowHeadersVisible = false;

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = SurfaceSubtle,
            ForeColor = TextPrimary,
            Font = BodyBoldFont,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 0, 6, 0),
            SelectionBackColor = SurfaceSubtle,
            SelectionForeColor = TextPrimary
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface,
            ForeColor = TextPrimary,
            Font = BodyFont,
            Padding = new Padding(6, 4, 6, 4),
            SelectionBackColor = PrimarySoft,
            SelectionForeColor = Primary
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = SurfaceAltRow,
            ForeColor = TextPrimary,
            Font = BodyFont,
            Padding = new Padding(6, 4, 6, 4),
            SelectionBackColor = PrimarySoft,
            SelectionForeColor = Primary
        };
    }
}
