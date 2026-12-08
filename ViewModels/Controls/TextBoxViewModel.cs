using IceTea.Pure.BaseModels;
using IceTea.Pure.Contracts;
using System.ComponentModel.DataAnnotations;

#pragma warning disable CS8618 // 在退出构造函数时，不可为 null 的字段必须包含非 null 值。请考虑添加 "required" 修饰符或声明为可为 null。
namespace IceTea.Wpf.Core.Demo.ViewModels.Controls
{
    internal class TextBoxViewModel : ValidationBase
    {
        private string _english;
        [RegularExpression(RegexConstants.EnglishWordPatternStr, ErrorMessage = "英文")]
        public string English
        {
            get => this._english;
            set
            {
                if (SetProperty<string>(ref _english, value))
                {
                    ValidateNotifyDataError();
                }
            }
        }

        private string _digit;
        [RegularExpression("^\\d+$", ErrorMessage = "数字")]
        public string Digit
        {
            get => _digit;
            set
            {
                if (SetProperty<string>(ref _digit, value))
                {
                    ValidateNotifyDataError();
                }
            }
        }

    }
}
