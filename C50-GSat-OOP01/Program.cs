class Program
{
    static void Main(string[] args)
    {
        #region Question1
        //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

        // solution => DeliveryAddress is a struct,its value type when copied to another variable we taked a seperated copy,
        // when modifying the copied variable does not affect the original variable

        // b) What happens when a Customer variable is copied into another variable and one variable modifies the object

        // solution => Customer is a class,it is a Reference Type. When a variable is copied, both variables refer to the same object in memory.

        // modifying the object through one variable affects the object accessed by the other variable.
        #endregion
    }
}