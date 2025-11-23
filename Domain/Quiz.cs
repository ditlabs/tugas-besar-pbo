using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugas_besar_pbo.Domain
{
    public class Quiz
    {
        public string Title { get; set; }
        public List<Question> Questions { get; set; }

        public Quiz(string title, List<Question> questions)
        {
            Title = title;
            Questions = questions;
        }
    }
}
