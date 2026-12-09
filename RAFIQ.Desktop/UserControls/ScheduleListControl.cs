using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Desktop.Theme;

namespace RAFIQ.Desktop.UserControls;

public class ScheduleListControl : UserControl
{
    private readonly DataGridView _grid;
    private readonly AntdUI.Label _lblEmpty;

    public ScheduleListControl()
    {
        Dock = DockStyle.Fill;
        BackColor = RafiqTheme.Surface;

        var gridCard = RafiqTheme.CreateCardPanel(RafiqTheme.Surface, RafiqTheme.CardRadius);
        gridCard.Dock = DockStyle.Fill;
        gridCard.Padding = new Padding(2);

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ScrollBars = ScrollBars.Both,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        RafiqTheme.StyleDataGridView(_grid);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Day", HeaderText = "Day", FillWeight = 100, MinimumWidth = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "StartTime", HeaderText = "Start Time", FillWeight = 90, MinimumWidth = 100 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "EndTime", HeaderText = "End Time", FillWeight = 90, MinimumWidth = 100 });

        _lblEmpty = new AntdUI.Label
        {
            Dock = DockStyle.Fill,
            Font = RafiqTheme.SubtitleFont,
            ForeColor = RafiqTheme.TextSecondary,
            Text = "No schedule slots available for this batch.",
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        gridCard.Controls.Add(_grid);
        gridCard.Controls.Add(_lblEmpty);
        Controls.Add(gridCard);
    }

    public void SetSchedules(IReadOnlyList<BatchScheduleResponse>? schedules)
    {
        _grid.Rows.Clear();

        if (schedules is null || schedules.Count == 0)
        {
            _grid.Visible = false;
            _lblEmpty.Visible = true;
            return;
        }

        _lblEmpty.Visible = false;
        _grid.Visible = true;

        foreach (var slot in schedules)
        {
            _grid.Rows.Add(
                slot.Day.ToString(),
                slot.StartTime ?? "-",
                slot.EndTime ?? "-");
        }
    }
}
