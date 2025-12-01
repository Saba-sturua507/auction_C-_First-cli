using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_C__console_Saba_Sturua.MethodsWhichHelpMe
{
    internal static class HelpingMethods
    {

        public static readonly DateOnly today = DateOnly.FromDateTime(DateTime.Now);

        private static readonly Dictionary<(string, string), decimal> conversionrates = new()
        {
                { ("GEL", "USD"), 0.35m },
                { ("GEL", "EUR"), 0.32m },
                { ("EUR", "USD"), 1.1m }
        };
        public static decimal ConversionRate(decimal amount,string Cur1,string Cur2)
        {
            if(Cur1 == Cur2)
            {
                return amount;
            }

            if(conversionrates.TryGetValue((Cur1,Cur2),out var rate))
            {
                return amount * rate;
            }

            if (conversionrates.TryGetValue((Cur2, Cur1), out var inverse))
            {
                return amount / inverse;
            }

            throw new ArgumentException($"it is not possible to conevrt between {Cur1} and {Cur2}");
        }

        public static string DataTimeConvertor(DateOnly Time)
        {
            return Time.ToString("dd MMMM yyyy").Trim();
        }

        public static DateOnly DateIntoDataOnly(string date)
        {
            return DateOnly.ParseExact(date,"dd/MM/yyyy",null);
        }

    }
}
