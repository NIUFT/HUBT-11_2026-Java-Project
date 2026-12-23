using System;
using System.Drawing;
using System.Windows.Forms;

public sealed class LoginForm : Form
{
    private readonly TextBox _txtUser = new TextBox();
    private readonly TextBox _txtPass = new TextBox { UseSystemPasswordChar = true };
    private readonly Button _btnLogin = new Button { Text = "Login", DialogResult = DialogResult.None };
    private readonly Button _btnCancel = new Button { Text = "Exit", DialogResult = DialogResult.Cancel };

    public string AuthenticatedUser { get; private set; }

    public LoginForm()
    {
        Text = "Application Login";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;
        AcceptButton = _btnLogin;
        CancelButton = _btnCancel;
        ClientSize = new Size(320, 150);

        var lblUser = new Label { Text = "Username:", Left = 16, Top = 18, Width = 85 };
        _txtUser.SetBounds(108, 15, 192, 24);

        var lblPass = new Label { Text = "Password:", Left = 16, Top = 52, Width = 85 };
        _txtPass.SetBounds(108, 49, 192, 24);

        _btnLogin.SetBounds(132, 98, 80, 30);
        _btnCancel.SetBounds(220, 98, 80, 30);

        _btnLogin.Click += OnLoginClick;

        Controls.AddRange(new Control[] { lblUser, _txtUser, lblPass, _txtPass, _btnLogin, _btnCancel });
    }

    private void OnLoginClick(object sender, EventArgs e)
    {
        string user = _txtUser.Text.Trim();
        string pass = _txtPass.Text;

        if (!IsValidCredentials(user, pass))
        {
            MessageBox.Show(
                "Invalid username or password.",
                "Login Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            _txtUser.Clear();
            _txtPass.Clear();
            _txtUser.Focus();
            return;
        }

        AuthenticatedUser = user;
        DialogResult = DialogResult.OK;
        Close();
    }

    private static bool IsValidCredentials(string user, string pass)
    {
        // Replace with your examiner-approved credential check or config lookup
        return string.Equals(user, "admin", StringComparison.Ordinal)
               && pass == "123456";
    }
}
