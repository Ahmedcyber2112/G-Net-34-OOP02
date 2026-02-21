using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP02
{
 
    
        #region a) Encapsulation:
        /*
         We have 2 problem 
        1- Owner و Balance معلنين كـ public مباشرة — أي كود خارجي يقدر يغيرهم بدون أي تحقق
        2- Balance ممكن يبقى سالب لأن مفيش validation في الـ SetBalance method


         */
        #endregion


        #region b)  Refactoring:
        public class BankAccount
        {
            private string owner;
            private double balance;

            public string Owner
            {
                get { return owner; }
                set { if (!string.IsNullOrEmpty(value)) owner = value; }
            }

            public double Balance
            {
                get { return balance; }
            }

            public void SetBalance(double amount)
            {
                if (amount >= 0)
                    balance = amount;
            }

        #endregion

        #region c) ليه exposing fields كـ public بعيد عن الـ OOP:
        /*
         1- Lack of Control: When fields are public, you have no control over how they are accessed or modified. This can lead to unintended consequences and bugs in your code.
         2- Encapsulation Violation: Exposing fields directly violates the principle of encapsulation, which is a fundamental concept in OOP. Encapsulation allows you to hide the internal state of an object and only expose necessary functionality through methods.
         3- Maintenance Issues: If you need to change the internal implementation of a class, having public fields can make it difficult to do so without breaking existing code that relies on those fields.
         4- Security Risks: Public fields can be modified by any code that has access to them, which can lead to security vulnerabilities if sensitive data is exposed.
         5- Lack of Abstraction: Exposing fields directly can make it harder to abstract away the details of how an object works, making it more difficult for other developers to understand and use your code effectively.
         */
        #endregion
    }
}
