using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_OOP02
{
    #region StudentRegister (Indexer)
    /*
     a) [this[int index] هو Indexer — بيخلينا نتعامل مع الـ object زي ما بنتعامل مع array باستخدام 
     b) لو حد كتب register[10] = "Ali" :   هيحصل   IndexOutOfRangeException لأن الـ array حجمها 5
     */
    #endregion

    #region Example:
    public class StudentRegister
    {
        private string[] students = new string[5];
        public string this[int index]
        {
            get
            {
                if (index >= 0 && index < students.Length)
                    return students[index];
                else
                    throw new IndexOutOfRangeException("Index must be between 0 and 4.");
            }
            set
            {
                if (index >= 0 && index < students.Length)
                    students[index] = value;
                else
                    throw new IndexOutOfRangeException("Index must be between 0 and 4.");
            }
        }
    }

    #endregion


    #region c) parameters (Overloading):
    /*
     نعم، الكلاس ممكن يبقى عنده أكتر من indexer — بشرط يختلفوا في نوع أو عدد الـ 
    */

    // Example:
    public class StudentRegisterWithMultipleIndexers
    {
        private string[] students = new string[5];
        private Dictionary<string, int> studentIds = new Dictionary<string, int>();
        public string this[int index]
        {
            get
            {
                if (index >= 0 && index < students.Length)
                    return students[index];
                else
                    throw new IndexOutOfRangeException("Index must be between 0 and 4.");
            }
            set
            {
                if (index >= 0 && index < students.Length)
                    students[index] = value;
                else
                    throw new IndexOutOfRangeException("Index must be between 0 and 4.");
            }
        }
        public int this[string name]
        {
            get
            {
                if (studentIds.ContainsKey(name))
                    return studentIds[name];
                else
                    throw new KeyNotFoundException("Student not found.");
            }
            set
            {
                studentIds[name] = value;
            }
        }
    }

    #endregion


}
