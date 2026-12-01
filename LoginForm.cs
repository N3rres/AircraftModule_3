namespace AircraftModule;

public sealed class LoginForm : Form
{
    private readonly TextBox _username = new() { Width = 280 };
    private readonly TextBox _password = new() { Width = 280, UseSystemPasswordChar = true };

    public bool IsAdmin { get; private set; }

    public LoginForm()
    {
        Text = "Вход — Программный модуль самолёты";
        ClientSize = new Size(380, 250);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var title = new Label { Text = "Авторизация", AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(25, 18) };
        var usernameLabel = new Label { Text = "Логин:", AutoSize = true, Location = new Point(28, 65) };
        _username.Location = new Point(28, 87);
        var passwordLabel = new Label { Text = "Пароль:", AutoSize = true, Location = new Point(28, 125) };
        _password.Location = new Point(28, 147);

        var login = new Button { Text = "Войти", Width = 125, Height = 32, Location = new Point(183, 200) };
        login.Click += (_, _) => TryLogin();
        var cancel = new Button { Text = "Выход", Width = 125, Height = 32, Location = new Point(28, 200), DialogResult = DialogResult.Cancel };
        Controls.AddRange(new Control[] { title, usernameLabel, _username, passwordLabel, _password, login, cancel });
        AcceptButton = login;
        CancelButton = cancel;
        ApplyDarkTheme();
    }

    private void TryLogin()
    {
        var username = _username.Text.Trim();
        var password = _password.Text;

        if (username == "user" && password == "user") IsAdmin = false;
        else if (username == "admin" && password == "1234") IsAdmin = true;
        else
        {
            MessageBox.Show("Неверный логин или пароль.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _password.Clear();
            _password.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ApplyDarkTheme()
    {
        BackColor = Color.FromArgb(24, 27, 33);
        ForeColor = Color.FromArgb(230, 233, 238);
        foreach (Control control in Controls)
        {
            control.ForeColor = ForeColor;
            if (control is Button button) { button.FlatStyle = FlatStyle.Flat; button.BackColor = Color.FromArgb(45, 55, 70); }
            else if (control is TextBox) control.BackColor = Color.FromArgb(32, 36, 43);
            else control.BackColor = BackColor;
        }
    }
}
