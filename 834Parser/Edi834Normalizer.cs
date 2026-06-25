using AptusEdiParser.Models.F834;
using System.Text.Json;

namespace _834FileParserConsole
{
    public static class Edi834Normalizer
    {
        public static ISA CloneAndSplitLoop2000ByLoop2300(
            ISA original)
        {
            if (original == null)
                return null;

            // 1. Clona TODO el padre original.
            var clone = DeepClone(original);

            // 2. Reemplaza solamente la lista Loop2000s dentro del clon.
            if (clone?.Groups?.Headers?.Loop2000 != null)
            {
                clone.Groups.Headers.Loop2000 =
                    SplitLoop2000ByLoop2300(clone.Groups.Headers.Loop2000);
            }

            // 3. Devuelve el clon normalizado.
            return clone;
        }

        private static T DeepClone<T>(T source)
        {
            if (source == null)
                return default;

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                IncludeFields = true
            };

            var json = JsonSerializer.Serialize(source, options);

            return JsonSerializer.Deserialize<T>(json, options);
        }

        private static List<INS> SplitLoop2000ByLoop2300(List<INS> source)
        {
            if (source == null)
                return new List<INS>();

            var result = new List<INS>();

            foreach (var loop2000 in source)
            {
                if (loop2000.Loop2300s == null || loop2000.Loop2300s.Count == 0)
                {
                    result.Add(loop2000);
                    continue;
                }

                foreach (var loop2300 in loop2000.Loop2300s)
                {
                    var newLoop2000 = CloneLoop2000(loop2000);

                    newLoop2000.Loop2300s = new List<Loop2300>
                {
                    loop2300
                };

                    result.Add(newLoop2000);
                }
            }

            return result;
        }

        private static INS CloneLoop2000(INS source)
        {
            if (source == null)
                return null;
            return new INS
            {
                // Base / IDs
                // OJO: normalmente NO clonas el ID si vas a insertar como nuevo registro.
                // Si solo es para exportar / mapear / transformar, puedes copiarlo.
                INSID = source.INSID,

                // INS segment
                INS01 = source.INS01,
                INS02 = source.INS02,
                INS03 = source.INS03,
                INS04 = source.INS04,
                INS05 = source.INS05,
                INS06 = source.INS06,
                INS08 = source.INS08,
                INS11 = source.INS11,
                INS12 = source.INS12,

                // REF
                REF = source.REF,
                SupplementalREF = source.SupplementalREF,

                // Dates
                DTP = source.DTP,

                // Lower loops
                Loop2100s = source.Loop2100s,

                // Esto se reemplaza luego con un solo Loop2300
                Loop2300s = source.Loop2300s,

                Loop2310s = source.Loop2310s,
                Loop2320s = source.Loop2320s,
                Loop2700s = source.Loop2700s
            };
        }
    }
}