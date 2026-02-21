using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP02
{
    #region  a) different between static & instance field
    /*
     1- Static Field: A static field is a variable that is shared among all instances of a class. It belongs to the class itself rather than any specific instance. Static fields are declared using the static keyword and can be accessed without creating an instance of the class.
     2- Instance Field: An instance field is a variable that belongs to a specific instance of a class. Each instance of the class has its own copy of the instance field. Instance fields are declared without the static keyword and can only be accessed through an instance of the class.
     */
    // Example:
    public class Order
    {
        public static int TotalOrders; // Static field shared among all instances
        public int OrderId; // Instance field unique to each instance
        public Order(int orderId)
        {
            OrderId = orderId;
            TotalOrders++; // Increment total orders whenever a new order is created
        }
    }
    #endregion


    #region b)  هل static method تقدر توصل لـ Item مباشرة؟
    /*
     لا، الـ static method لا تستطيع الوصول إلى الـ instance field مباشرة لأنها لا تنتمي إلى أي كائن معين. الـ static method يمكنها فقط الوصول إلى الـ static fields أو الـ static methods الأخرى في نفس الكلاس.
     */

    //Example:
    public class OrderWithStaticMethod
    {
        public static int TotalOrders; // Static field shared among all instances
        public int OrderId; // Instance field unique to each instance
        public OrderWithStaticMethod(int orderId)
        {
            OrderId = orderId;
            TotalOrders++; // Increment total orders whenever a new order is created
        }
        public static void DisplayTotalOrders()
        {
            Console.WriteLine($"Total Orders: {TotalOrders}"); // Can access static field but not instance field
        }
    }

    #endregion

}
