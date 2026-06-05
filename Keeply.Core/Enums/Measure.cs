using System.ComponentModel;

namespace Keeply.Core.Enums
{
    public enum Measure
    {
        [Description("кг")]
        Kilograms,
        [Description("г")]
        Grams,
        [Description("мл")]
        Milliliters,
        [Description("л")]
        Liters,
        [Description("шт")]
        Pieces
    }
}
