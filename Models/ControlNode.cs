using IceTea.Pure.Utils;
using Prism.Mvvm;

namespace IceTea.Wpf.Core.Demo.Models
{
    public class ControlNode : BindableBase
    {
        public ControlNode(string name)
        {
            Name = name;
            Items = new List<ControlNode>();
        }

        public string Name { get; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { SetProperty(ref _isSelected, value); }
        }

        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set { SetProperty(ref _isExpanded, value); }
        }

        public IList<ControlNode> Items { get; }

        public ControlNode Add(ControlNode item)
        {
            item.AssertNotNull(nameof(item));

            this.Items.Add(item);

            return this;
        }
    }
}