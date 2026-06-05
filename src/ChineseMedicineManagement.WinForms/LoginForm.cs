using System;
using System.Windows.Forms;
using ChineseMedicineManagement.WinForms.Auth;

namespace ChineseMedicineManagement.WinForms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;
        public Role LoggedInRole { get; private set; }
        public string DisplayName { get; private set; }

        public LoginForm() : this(new InMemoryAuthService()) { }

        public LoginForm(IAuthService authService)
        {
            _authService = authService;
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_authService.Login(txtUsername.Text.Trim(), txtPassword.Text, out var role, out var displayName))
            {
                LoggedInRole = role;
                DisplayName = displayName;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("登录失败，请检查用户名密码。", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
