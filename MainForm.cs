namespace AircraftModule;

public sealed class MainForm : Form
{
    private readonly TextBox _search = new() { PlaceholderText = "Название, производитель, страна или место базирования", Width = 300 };
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    private readonly NumericUpDown _speed = new() { Minimum = 0, Maximum = 4000, Width = 90, Increment = 50 };
    private readonly NumericUpDown _range = new() { Minimum = 0, Maximum = 25000, Width = 100, Increment = 500 };
    private readonly ComboBox _sort = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly ComboBox _sortDirection = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly Label _status = new() { AutoSize = true, Text = "Готово" };
    private List<Aircraft> _shown = new();
    private readonly bool _isAdmin;

    public MainForm(bool isAdmin)
    {
        _isAdmin = isAdmin;
        Text = _isAdmin ? "Программный модуль самолёты — Администратор" : "Программный модуль самолёты — Пользователь";
        Width = 1400; Height = 850; MinimumSize = new Size(1050, 650);
        StartPosition = FormStartPosition.CenterScreen;
        BuildUi();
        ApplyDarkTheme(this);
        Load += (_, _) => RefreshResults();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(10) };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        var header = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Padding = new Padding(0, 0, 0, 8) };
        header.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) }); header.Controls.Add(_search);
        header.Controls.Add(new Label { Text = "Тип:", AutoSize = true, Padding = new Padding(8, 7, 0, 0) });
        _type.Items.AddRange(new object[] { "Все типы", "Пассажирский", "Дальнемагистральный", "Лёгкий", "Истребитель", "Грузовой", "Региональный" }); _type.SelectedIndex = 0; header.Controls.Add(_type);
        header.Controls.Add(new Label { Text = "Скорость от:", AutoSize = true, Padding = new Padding(8, 7, 0, 0) }); header.Controls.Add(_speed);
        header.Controls.Add(new Label { Text = "Дальность от:", AutoSize = true, Padding = new Padding(8, 7, 0, 0) }); header.Controls.Add(_range);

        header.Controls.Add(new Label { Text = "Сортировать по:", AutoSize = true, Padding = new Padding(8, 7, 0, 0) });
        _sort.Items.AddRange(new object[] { "Названию", "Производителю", "Стране", "Типу", "Скорости", "Дальности", "Высоте", "Пассажирам", "Месту базирования" });
        _sort.SelectedIndex = 0; header.Controls.Add(_sort);
        _sortDirection.Items.AddRange(new object[] { "По возрастанию", "По убыванию" }); _sortDirection.SelectedIndex = 0; header.Controls.Add(_sortDirection);

        var searchButton = new Button { Text = "Найти", AutoSize = true }; searchButton.Click += (_, _) => RefreshResults(); header.Controls.Add(searchButton);
        var resetButton = new Button { Text = "Сбросить", AutoSize = true };
        resetButton.Click += (_, _) => { _search.Clear(); _type.SelectedIndex = 0; _speed.Value = 0; _range.Value = 0; _sort.SelectedIndex = 0; _sortDirection.SelectedIndex = 0; RefreshResults(); };
        header.Controls.Add(resetButton);

        var aboutButton = new Button { Text = "О программе", AutoSize = true };
        aboutButton.Click += (_, _) =>
        {
            using var about = new AboutForm();
            about.ShowDialog(this);
        };
        header.Controls.Add(aboutButton);

        if (_isAdmin)
        {
            var addButton = new Button { Text = "Добавить самолёт", AutoSize = true }; addButton.Click += (_, _) => EditAircraft(null); header.Controls.Add(addButton);
            var editButton = new Button { Text = "Редактировать", AutoSize = true }; editButton.Click += (_, _) => { if (Selected() is { } a) EditAircraft(a); }; header.Controls.Add(editButton);
            var deleteButton = new Button { Text = "Удалить", AutoSize = true }; deleteButton.Click += (_, _) => DeleteSelected(); header.Controls.Add(deleteButton);
        }
        else
        {
            header.Controls.Add(new Label { Text = "Режим пользователя — только просмотр", AutoSize = true, Padding = new Padding(10, 7, 0, 0), ForeColor = Color.LightGray });
        }

        root.Controls.Add(header, 0, 0);
        ConfigureGrid();
        root.Controls.Add(_grid, 0, 1);
        root.Controls.Add(_status, 0, 2);
        _search.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { RefreshResults(); e.SuppressKeyPress = true; } };
        _grid.CellDoubleClick += (_, _) => { if (Selected() is { } a) ShowDetails(a); };
        _sort.SelectedIndexChanged += (_, _) => RefreshResults();
        _sortDirection.SelectedIndexChanged += (_, _) => RefreshResults();
    }

    private static void ApplyDarkTheme(Control control)
    {
        var bg = Color.FromArgb(24, 27, 33); var panel = Color.FromArgb(32, 36, 43); var fg = Color.FromArgb(230, 233, 238); var accent = Color.FromArgb(55, 105, 160);
        control.BackColor = bg; control.ForeColor = fg;
        if (control is DataGridView grid)
        {
            grid.BackgroundColor = bg; grid.BorderStyle = BorderStyle.None; grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = panel; grid.ColumnHeadersDefaultCellStyle.ForeColor = fg;
            grid.DefaultCellStyle.BackColor = bg; grid.DefaultCellStyle.ForeColor = fg; grid.DefaultCellStyle.SelectionBackColor = accent; grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(28, 32, 39); grid.GridColor = Color.FromArgb(55, 60, 70);
        }
        if (control is Button b) { b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderColor = Color.FromArgb(70, 80, 95); b.BackColor = panel; b.ForeColor = fg; }
        if (control is TextBox or ComboBox or NumericUpDown) { control.BackColor = panel; control.ForeColor = fg; }
        foreach (Control child in control.Controls) ApplyDarkTheme(child);
    }

    private void ConfigureGrid()
    {
        AddColumn("Name", "Название", 150); AddColumn("Manufacturer", "Производитель", 100); AddColumn("Country", "Страна", 90);
        AddColumn("Type", "Тип", 115); AddColumn("MaxSpeed", "Скорость км/ч", 80); AddColumn("RangeKm", "Дальность км", 85);
        AddColumn("MaxAltitude", "Высота м", 80); AddColumn("PassengerCapacity", "Пассажиров", 70); AddColumn("BaseName", "Место базирования", 150);
    }
    private void AddColumn(string property, string header, int minWidth) => _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, MinimumWidth = minWidth, SortMode = DataGridViewColumnSortMode.NotSortable });

    private void RefreshResults()
    {
        _shown = Database.Search(_search.Text, _type.SelectedItem?.ToString() ?? "Все типы", _speed.Value == 0 ? null : (int)_speed.Value, _range.Value == 0 ? null : (int)_range.Value);
        bool descending = _sortDirection.SelectedIndex == 1;
        _shown = (_sort.SelectedIndex, descending) switch
        {
            (0, false) => _shown.OrderBy(a => a.Name).ToList(), (0, true) => _shown.OrderByDescending(a => a.Name).ToList(),
            (1, false) => _shown.OrderBy(a => a.Manufacturer).ToList(), (1, true) => _shown.OrderByDescending(a => a.Manufacturer).ToList(),
            (2, false) => _shown.OrderBy(a => a.Country).ToList(), (2, true) => _shown.OrderByDescending(a => a.Country).ToList(),
            (3, false) => _shown.OrderBy(a => a.Type).ToList(), (3, true) => _shown.OrderByDescending(a => a.Type).ToList(),
            (4, false) => _shown.OrderBy(a => a.MaxSpeed).ToList(), (4, true) => _shown.OrderByDescending(a => a.MaxSpeed).ToList(),
            (5, false) => _shown.OrderBy(a => a.RangeKm).ToList(), (5, true) => _shown.OrderByDescending(a => a.RangeKm).ToList(),
            (6, false) => _shown.OrderBy(a => a.MaxAltitude).ToList(), (6, true) => _shown.OrderByDescending(a => a.MaxAltitude).ToList(),
            (7, false) => _shown.OrderBy(a => a.PassengerCapacity).ToList(), (7, true) => _shown.OrderByDescending(a => a.PassengerCapacity).ToList(),
            (8, false) => _shown.OrderBy(a => a.BaseName).ToList(), (8, true) => _shown.OrderByDescending(a => a.BaseName).ToList(),
            _ => _shown.OrderBy(a => a.Name).ToList()
        };
        _grid.DataSource = null; _grid.DataSource = _shown;
        _status.Text = $"Найдено самолётов: {_shown.Count}. Дважды щёлкните строку для подробных характеристик.";
    }

    private Aircraft? Selected() => _grid.CurrentRow?.DataBoundItem as Aircraft;

    private void ShowDetails(Aircraft a)
    {
        MessageBox.Show($"Название: {a.Name}\nПроизводитель: {a.Manufacturer}\nСтрана: {a.Country}\nТип: {a.Type}\nМаксимальная скорость: {a.MaxSpeed} км/ч\nДальность полёта: {a.RangeKm} км\nМаксимальная высота: {a.MaxAltitude} м\nПассажировместимость: {a.PassengerCapacity}\nМесто базирования: {a.BaseName}", a.Name, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void DeleteSelected()
    {
        if (!_isAdmin) return;
        if (Selected() is not { } a) { MessageBox.Show("Сначала выберите самолёт."); return; }
        if (MessageBox.Show($"Удалить запись «{a.Name}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) { Database.Delete(a.Id); RefreshResults(); }
    }

    private void EditAircraft(Aircraft? existing)
    {
        if (!_isAdmin) return;
        using var dialog = new AircraftDialog(existing);
        if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result is { } result) { Database.Save(result); RefreshResults(); }
    }
}
