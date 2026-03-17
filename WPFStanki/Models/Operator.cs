using System;
using System.Collections.Generic;
using System.Xml.Linq;



namespace WPFStanki.Models
{
    public class Operator
    {
        public int Id { get; set; }

        public string Surname { get; set; } = null;

        public string Name { get; set; } = null;

        public string Patronymic { get; set; } = null;

        public string Login { get; set; } = null;

        public string Password { get; set; } = null;

        public int? PostId { get; set; }

        public  Post Post { get; set; }
        public string FullName => $"{Surname} {Name} {Patronymic}".Trim();
    }
}

