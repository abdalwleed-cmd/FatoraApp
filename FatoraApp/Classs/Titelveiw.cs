using System;
using System.Collections.Generic;
using System.Text;

namespace FatoraApp.Classs
{
    public class Titelveiw
    {
        public string itemname { get; set; } = string.Empty;
        public double wighit { get; set; }
        public double price { get; set; }
        public double tare { get; set; }
        public double total => wighit * price;

    }
    public class InvoiceState()
    {
        public string Custmarname { get; set; } = string.Empty;
        public List<Titelveiw> Items { get; set; } = new List<Titelveiw>();
        public double TotalAmount => Items.Sum(x => x.total);
        public double TotalTare => Items.Sum(x => x.tare);








    }
}
