using System.Windows.Forms;

namespace knockSharp
{
    public class Message
    {
        public static bool ShowStatusChk(StatusChk status, TextBox textbox)
        {
            switch (status)
            {
                case StatusChk.Ok: return true;
                case StatusChk.ErrorType:
                    MessageBox.Show($"Ошибка в поле {textbox.Tag} \n ErrorType",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.DefaultDesktopOnly);
                    return false;
                case StatusChk.InvalidInput:
                    MessageBox.Show($"Ошибка в поле {textbox.Tag} \n InvalidInput",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.DefaultDesktopOnly);
                    return false;

                case StatusChk.LengthNull:
                    MessageBox.Show($"Ошибка в поле {textbox.Tag} \n LengthNull",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.DefaultDesktopOnly);
                    return false;

                case StatusChk.Unknow:
                    MessageBox.Show($"Ошибка в поле {textbox.Tag} \n Unknow",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.DefaultDesktopOnly);
                    return false;
            }
            return false;
        }
    }
}
