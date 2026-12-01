namespace AircraftModule;

public sealed class AboutForm : Form
{
    public AboutForm()
    {
        Text = "О программе — Самолёты";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(680, 590);
        BackColor = Color.FromArgb(24, 27, 33);
        ForeColor = Color.FromArgb(230, 233, 238);

        var title = new Label
        {
            Text = "Программный модуль «Самолёты»",
            Dock = DockStyle.Top,
            Height = 58,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            ForeColor = Color.White
        };

        var description = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(32, 36, 43),
            ForeColor = Color.FromArgb(230, 233, 238),
            Font = new Font("Segoe UI", 10),
            DetectUrls = false,
            ScrollBars = RichTextBoxScrollBars.Vertical,
            Text =
                "НАЗНАЧЕНИЕ ПРОГРАММЫ\n" +
                "Приложение предназначено для хранения, просмотра и обработки сведений о воздушных судах. Оно позволяет получать информацию о моделях самолётов, их производителях, странах, технических характеристиках и местах базирования.\n\n" +
                "ОСНОВНЫЕ ВОЗМОЖНОСТИ\n" +
                "• Просмотр списка самолётов и подробных характеристик.\n" +
                "• Поиск по названию, производителю, стране и месту базирования.\n" +
                "• Фильтрация по типу самолёта, минимальной скорости и дальности полёта.\n" +
                "• Сортировка по названию, производителю, стране, типу, скорости, дальности, высоте, пассажировместимости и месту базирования.\n" +
                "• Добавление, редактирование и удаление записей (для администратора).\n\n" +
                "РОЛИ ПОЛЬЗОВАТЕЛЕЙ\n" +
                "Администратор — имеет доступ к просмотру, поиску, фильтрации, сортировке, а также к добавлению, изменению и удалению записей.\n\n" +
                "Обычный пользователь — может просматривать сведения о самолётах, выполнять поиск, фильтрацию и сортировку. Изменение записей ему недоступно.\n\n" +
                "УЧЁТНЫЕ ЗАПИСИ ДЛЯ ДЕМОНСТРАЦИИ\n" +
                "Администратор: логин admin, пароль 1234.\n" +
                "Пользователь: логин user, пароль user.\n\n" +
                "ТЕХНОЛОГИИ\n" +
                "Язык программирования: C#.\n" +
                "Платформа: .NET 10.\n" +
                "Графический интерфейс: Windows Forms.\n" +
                "Хранение данных: SQLite.\n\n" +
        };

        var closeButton = new Button
        {
            Text = "Закрыть",
            Width = 110,
            Height = 34,
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(45, 55, 70),
            ForeColor = Color.FromArgb(230, 233, 238)
        };
        closeButton.FlatAppearance.BorderColor = Color.FromArgb(70, 80, 95);
        closeButton.Click += (_, _) => Close();

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(0, 8, 12, 8), BackColor = BackColor };
        closeButton.Location = new Point(footer.Width - closeButton.Width - 12, 8);
        footer.Resize += (_, _) => closeButton.Location = new Point(footer.ClientSize.Width - closeButton.Width - 12, 8);
        footer.Controls.Add(closeButton);

        Controls.Add(description);
        Controls.Add(footer);
        Controls.Add(title);
    }
}
