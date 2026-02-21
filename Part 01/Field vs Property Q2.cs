using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP02
{
    #region Field
    /*
     1- Deffinition: A field is a variable that is declared directly in a class or struct. It can be of any data type and can be accessed directly by other code that has access to the class or struct.
     2- logices: non logical, just data storage.
        3- Encapsulation: Fields can be encapsulated by making them private and providing public properties or methods to access and modify their values ( weak ).
      */
    #endregion
    #region Property
    /*
     1- Deffinition: A property is a member of a class that provides a flexible mechanism to read, write, or compute the value of a private field. Properties can have get and set accessors that allow you to control how the value is accessed and modified.
     2- logices: logical, can contain validation or other logic in the get and set accessors.
     3- Encapsulation: Properties provide better encapsulation than fields because they allow you to control how the data is accessed and modified, which can help prevent unintended consequences and bugs in your code ( strong ).
      */
    #endregion

    #region Example
    /*
     نعم، الـ Property ممكن تحتوي على logic:
    */
    public class Person
    {
        private int age;
        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0 && value <= 120)
                    age = value;
                else
                    throw new ArgumentOutOfRangeException("Age must be between 0 and 120.");
            }
        }
    }

    #endregion
}
