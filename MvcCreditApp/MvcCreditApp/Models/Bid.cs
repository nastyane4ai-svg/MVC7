using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MvcCreditApp.Models
{
    public class Bid
    {
        public virtual int BidId { get; set; }

        [DisplayName("Имя заявителя")]
        [Required]
        public virtual string Name { get; set; }

        [DisplayName("Название кредита")]
        [Required]
        public virtual string CreditHead { get; set; }

        [DisplayName("Дата подачи заявки")]
        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yy}")]
        public virtual DateTime bidDate { get; set; }
    }
}