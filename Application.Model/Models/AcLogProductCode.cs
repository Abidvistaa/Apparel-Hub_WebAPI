using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.Model.Models
{
    public partial class AcLogProductCode
    {
        public int Id { get; set; }
        public int FId { get; set; }
        public string Code { get; set; }     
        public string DescInEnglish { get; set; }
        public string DescInSpanish { get; set; }
        public string DescInOther { get; set; }
        public Nullable<bool> IsOtherDesc { get; set; }
        public Nullable<decimal> Price { get; set; }
        public string Unit { get; set; }
        public Nullable<System.DateTime> ActionDate { get; set; }
        public string AlphaNumericCode { get; set; }
        public Nullable<decimal> C1Price { get; set; }
        public string C1Description { get; set; }
        public Nullable<decimal> DiscountPrice { get; set; }
        public Nullable<int> DiscountPriceDuration { get; set; }
        public string ProductType { get; set; }
        public int ReserveQty { get; set; }
        public int IsDelete { get; set; }
        public string Status { get; set; }
        public string Nickname { get; set; }
        public string CustomerName { get; set; }
        public Nullable<decimal> EstWeight { get; set; }
        public string IsIncoming { get; set; }
        public string ActionBy { get; set; }
        public string ActionStatus { get; set; }
        public string GaylordStatus { get; set; }
        public string WoodenStatus { get; set; }
        public string BycycleStatus { get; set; }
    }
}
