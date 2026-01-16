// See https://aka.ms/new-console-template for more information
static string say (int num)
{

    var units = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    var tens = new[] { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
    var scales = new[] { "", "thousand", "million", "billion" };


    if (num < 20) //units
    {
        return units[num];

    }
    else if (num < 100) //tens
    {
        return tens[num / 10] + (num % 10 != 0 ? " " + units[num % 10] : "");
    }
    else if (num < 1000) //hundreds
    {
        return units[num / 100] + " hundred" + (num % 100 != 0 ? " " + say(num % 100) : "");
    }
    else
    {
        for (int i = 0; i < scales.Length; i++) //loop through thousand, million, billion scales
        {
            int scaleValue = (int)Math.Pow(1000, i);
            if (num < scaleValue * 1000)
            {
                return say(num / scaleValue) + " " + scales[i] + (num % scaleValue != 0 ? " " + say(num % scaleValue) : "");
            }
        }
    }
    return "";
}
    Console.WriteLine(say(9541245));
