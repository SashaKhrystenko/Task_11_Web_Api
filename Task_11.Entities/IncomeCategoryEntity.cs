using System.Collections.Generic;

namespace Task_11.Entities
{
    public class IncomeCategoryEntity
    {
        public string Name { get; set; }

        public ICollection<IncomeEntity> Incomes { get; set; }
    }
}
