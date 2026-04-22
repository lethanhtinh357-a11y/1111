namespace SupermarketManagement.Helpers
{
    public static class UnitConversionHelper
    {
        public static string FormatStockQuantity(int quantity, int conversionRatio, string smallUnit, string largeUnit)
        {
            if (conversionRatio <= 1)
            {
                return $"{quantity} {smallUnit}";
            }

            int largeUnits = quantity / conversionRatio;
            int remainingSmallUnits = quantity % conversionRatio;

            if (largeUnits == 0)
            {
                return $"{remainingSmallUnits} {smallUnit}";
            }
            else if (remainingSmallUnits == 0)
            {
                return $"{largeUnits} {largeUnit}";
            }
            else
            {
                return $"{largeUnits} {largeUnit} + {remainingSmallUnits} {smallUnit}";
            }
        }

        public static (int largeUnits, int smallUnits) ConvertToUnits(int quantity, int conversionRatio)
        {
            if (conversionRatio <= 1)
            {
                return (0, quantity);
            }

            int largeUnits = quantity / conversionRatio;
            int remainingSmallUnits = quantity % conversionRatio;

            return (largeUnits, remainingSmallUnits);
        }

        public static int ConvertToSmallUnit(int largeUnits, int smallUnits, int conversionRatio)
        {
            return (largeUnits * conversionRatio) + smallUnits;
        }

        public static string GetStockDisplay(int quantity, int conversionRatio, string smallUnit, string largeUnit)
        {
            var (large, small) = ConvertToUnits(quantity, conversionRatio);
            
            if (conversionRatio <= 1 || large == 0)
            {
                return $"{quantity} {smallUnit}";
            }
            
            return $"{large} {largeUnit} + {small} {smallUnit}";
        }
    }
}
