using System.Collections.Generic;
using System.Windows;

namespace Warehouse.Views
{
    public partial class ReferenceView : Window
    {
        public ReferenceView(string title, List<string> items)
        {
            InitializeComponent();
            tbTitle.Text = title;
            var numberedItems = new List<NumberedItem>();
            int i = 1;
            foreach (var item in items)
            {
                numberedItems.Add(new NumberedItem { Number = i++, Name = item });
            }
            lbItems.ItemsSource = numberedItems;
        }

        private class NumberedItem
        {
            public int Number { get; set; }
            public string Name { get; set; }
            public string DisplayName => $"{Number}. {Name}";
        }
    }
}