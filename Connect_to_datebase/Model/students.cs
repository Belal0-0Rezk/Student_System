using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect_to_datebase.Model
{
   public class students
    {
        [Key]
        public int std_id { get; set; }
        public string username { get; set; }

        public students() { }
        public students(string Name)
        {
            username = Name;
        }

        

        public override string ToString() { return $"This is your name : {username}\n"; }
    }
}
