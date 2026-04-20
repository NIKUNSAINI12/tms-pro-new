using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Printing.Models
{
    public class ModelAutoCompleteResult
    {
        public ModelAutoCompleteResult()
        {
            this.Name = string.Empty;
            this.Value = string.Empty;
        }

        public string Name { get; set; }

        public string Value { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public Xamarin.Forms.Color BackgroundColor { get; set; }
    }
}
