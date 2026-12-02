namespace FitTrack;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLogin(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
        {
            await DisplayAlertAsync("Lỗi", "Vui lòng nhập đầy đủ thông tin", "OK");
            return;
        }
        if (txtEmail.Text?.Contains("admin", StringComparison.OrdinalIgnoreCase) == true)
            await Shell.Current.GoToAsync("//AdminPage");
        else
            await Shell.Current.GoToAsync("//main");
    }

    private async void OnForgot(object sender, EventArgs e)
    {
        string email = await DisplayPromptAsync("Quên mật khẩu",
            "Nhập email/số điện thoại để nhận mã OTP:");
        if (!string.IsNullOrWhiteSpace(email))
            await DisplayAlertAsync("Đã gửi", "Mã OTP đã được gửi (demo).", "OK");
    }
    private async void OnRegister(object sender, TappedEventArgs e)
    {
        string email = await DisplayPromptAsync("Đăng ký tài khoản", "Nhập email của bạn:");
        if (string.IsNullOrWhiteSpace(email))
            return;

        string pass = await DisplayPromptAsync("Đăng ký tài khoản", "Tạo mật khẩu:");
        if (string.IsNullOrWhiteSpace(pass))
            return;

        txtEmail.Text = email;
        txtPass.Text = pass;
        await DisplayAlertAsync("Thành công", "Đã tạo tài khoản! Nhấn Đăng nhập để tiếp tục.", "OK");
    }
}
     