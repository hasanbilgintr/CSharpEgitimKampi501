using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi501.Dtos
{
    public class CreateProductDto
    {
        //create işleminde id otomatik olduğu için sildik
        //public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string ProductCategory { get; set; }

        public int ProductStock { get; set; }

        public decimal ProductPrice { get; set; }

    }
}

//katmanlar arası veri taşımak için kullanıcaz
// eşleştirmek için kullanıcaz.
//Dto = Data Transfer Obkect demektir.
