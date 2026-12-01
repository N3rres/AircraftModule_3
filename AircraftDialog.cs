namespace AircraftModule;

public sealed class AircraftDialog : Form
{
    private readonly TextBox _name = new(); private readonly TextBox _manufacturer = new(); private readonly TextBox _country = new();
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _speed = new() { Minimum = 0, Maximum = 4000 };
    private readonly NumericUpDown _range = new() { Minimum = 0, Maximum = 25000 };
    private readonly NumericUpDown _altitude = new() { Minimum = 0, Maximum = 30000 };
    private readonly NumericUpDown _capacity = new() { Minimum = 0, Maximum = 1000 };
    private readonly TextBox _base = new(); private readonly NumericUpDown _lat = new() { Minimum = -90, Maximum = 90, DecimalPlaces = 6, Increment = 0.1M };
    private readonly NumericUpDown _lon = new() { Minimum = -180, Maximum = 180, DecimalPlaces = 6, Increment = 0.1M };
    private readonly int _id;
    public Aircraft? Result { get; private set; }

    public AircraftDialog(Aircraft? source)
    {
        _id = source?.Id ?? 0;
        Text = source is null ? "Добавление самолёта" : "Редактирование самолёта"; Width = 520; Height = 600; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; MaximizeBox = false; MinimizeBox = false;
        _type.Items.AddRange(new object[] { "Пассажирский", "Дальнемагистральный", "Лёгкий", "Истребитель", "Грузовой", "Региональный", "Военный", "Другой" });
        var fields = new (string Label, Control Control)[] { ("Название",_name),("Производитель",_manufacturer),("Страна",_country),("Тип",_type),("Макс. скорость (км/ч)",_speed),("Дальность (км)",_range),("Макс. высота (м)",_altitude),("Пассажировместимость",_capacity),("Место базирования",_base),("Широта",_lat),("Долгота",_lon) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = fields.Length + 1, AutoScroll = true };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        for (int i = 0; i < fields.Length; i++) { var f = fields[i]; layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); layout.Controls.Add(new Label { Text = f.Label, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, i); f.Control.Dock = DockStyle.Fill; layout.Controls.Add(f.Control, 1, i); }
        var save = new Button { Text = "Сохранить", DialogResult = DialogResult.None, AutoSize = true }; save.Click += (_, _) => SaveAndClose();
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, AutoSize = true };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true }; buttons.Controls.Add(cancel); buttons.Controls.Add(save);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45)); layout.Controls.Add(buttons, 0, fields.Length); layout.SetColumnSpan(buttons, 2); Controls.Add(layout); AcceptButton = save; CancelButton = cancel;
        ApplyDarkTheme(this);
        if (source is not null) { _name.Text=source.Name; _manufacturer.Text=source.Manufacturer; _country.Text=source.Country; _type.SelectedItem=source.Type; if (_type.SelectedIndex<0) _type.SelectedIndex=0; _speed.Value=source.MaxSpeed; _range.Value=source.RangeKm; _altitude.Value=source.MaxAltitude; _capacity.Value=source.PassengerCapacity; _base.Text=source.BaseName; _lat.Value=(decimal)source.Latitude; _lon.Value=(decimal)source.Longitude; } else _type.SelectedIndex = 0;
    }

    private static void ApplyDarkTheme(Control control)
    {
        var bg = Color.FromArgb(24, 27, 33); var panel = Color.FromArgb(32, 36, 43); var fg = Color.FromArgb(230, 233, 238);
        control.BackColor = bg; control.ForeColor = fg;
        if (control is Button b) { b.FlatStyle = FlatStyle.Flat; b.BackColor = panel; b.ForeColor = fg; }
        if (control is TextBox or ComboBox or NumericUpDown) { control.BackColor = panel; control.ForeColor = fg; }
        foreach (Control child in control.Controls) ApplyDarkTheme(child);
    }

    private void SaveAndClose()
    {
        if (string.IsNullOrWhiteSpace(_name.Text) || string.IsNullOrWhiteSpace(_manufacturer.Text) || string.IsNullOrWhiteSpace(_base.Text)) { MessageBox.Show("Заполните название, производителя и место базирования."); return; }
        Result = new Aircraft { Id=_id, Name=_name.Text.Trim(), Manufacturer=_manufacturer.Text.Trim(), Country=_country.Text.Trim(), Type=_type.SelectedItem?.ToString() ?? "Другой", MaxSpeed=(int)_speed.Value, RangeKm=(int)_range.Value, MaxAltitude=(int)_altitude.Value, PassengerCapacity=(int)_capacity.Value, BaseName=_base.Text.Trim(), Latitude=(double)_lat.Value, Longitude=(double)_lon.Value };
        DialogResult = DialogResult.OK; Close();
    }
}
