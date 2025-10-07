using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect_to_datebase.Model
{
    class competences
    {
        [Key]
        public int comp_id { get; set; }
        public string comp_name { get; set; }
        public int comp_grade { get; set; }

        public competences() { }
        public competences(string comp_Name, int Grade)
        {
            comp_name = comp_Name;
            comp_grade = Grade;
        }



        public override string ToString() { return $"This is your competence name : {comp_name}\n Grade : {comp_grade}\n"; }
    }
}
