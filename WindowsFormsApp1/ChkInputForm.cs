using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace knockSharp
{
    public enum StatusChk
    {
        Ok           = 0,
        LengthNull   = 1, // Пустая строка
        ErrorType    = 2, // Ошибка типа данных
        InvalidInput = 3, // Ошибка ввода (длина, паттерн)
        Unknow       = 10,// Все остальное
    }
    
    public class ChkInputForm
    {
        public static StatusChk ChkTextboxPort(TextBox textbox)
            {
                if (textbox.Text == "" || textbox.Text.Contains(" "))
                    return StatusChk.LengthNull;
                else
                {

                    if (!int.TryParse(textbox.Text, out int number) || number > 65535) // Проверка на то что введенны числа и число не более 65535
                        return StatusChk.InvalidInput;

                    return StatusChk.Ok;
                }
            }
        
        public static StatusChk ChkTextboxIP(TextBox textBox_addr)
        {
            string pattern = @"^(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";

            if (textBox_addr.Text == "")// если поле IP пустое 
                return StatusChk.LengthNull;
            else
            {
                if (!Regex.IsMatch(textBox_addr.Text, pattern)) // проверка ip на корректный ввод
                    return StatusChk.InvalidInput;

                else return StatusChk.Ok;
            }
            
        }
        
    }


}
