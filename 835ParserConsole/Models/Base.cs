using AutoMapper.Configuration.Annotations;

namespace _835ParserConsole.Models
{
    public class Base : IMain
    {
        public Base()
        {
            File835Id = Global.File835Id;
        }

        [Ignore]
        public long File835Id { get; set; }
    }
}