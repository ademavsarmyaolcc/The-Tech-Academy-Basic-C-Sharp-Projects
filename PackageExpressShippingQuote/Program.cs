using System; // Provides Console for displaying prompts and reading user input.
using System.Globalization; // Provides culture-independent parsing and currency-number formatting.

namespace PackageExpressShippingQuote; // Groups the shipping quote application's code.

// Defines the application's entry-point class.
internal static class Program
{
    // Starts the console application and runs the shipping-quote workflow.
    private static void Main()
    {
        // Prints the required welcome message as the first line shown to the user.
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Requests and reads the package weight before collecting any dimensions.
        decimal weight = ReadMeasurement("Please enter the package weight:");

        // Stops the application with the required message when the package is too heavy.
        if (weight > 50m)
        {
            // Explains that packages over 50 pounds cannot be shipped.
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");

            // Ends the application without asking for dimensions or calculating a quote.
            return;
        }

        // Requests and reads the package width.
        decimal width = ReadMeasurement("Please enter the package width:");

        // Requests and reads the package height.
        decimal height = ReadMeasurement("Please enter the package height:");

        // Requests and reads the package length.
        decimal length = ReadMeasurement("Please enter the package length:");

        // Adds the three dimensions to determine whether the package is oversized.
        decimal dimensionTotal = width + height + length;

        // Stops the application with the required message when the dimensions total more than 50.
        if (dimensionTotal > 50m)
        {
            // Explains that packages whose dimensions total more than 50 cannot be shipped.
            Console.WriteLine("Package too big to be shipped via Package Express.");

            // Ends the application without calculating or displaying a quote.
            return;
        }

        // Multiplies all three dimensions by the weight, then divides the product by 100 for the quote.
        decimal quote = (height * width * length * weight) / 100m;

        // Prints the quote with a dollar sign and exactly two decimal places using a consistent decimal point.
        Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("F2", CultureInfo.InvariantCulture));

        // Prints the required thank-you message after displaying the quote.
        Console.WriteLine("Thank you!");
    }

    // Displays a measurement prompt and returns the user's numeric response.
    private static decimal ReadMeasurement(string prompt)
    {
        // Repeats the prompt until the user supplies a valid decimal number.
        while (true)
        {
            // Asks the user for the current package measurement.
            Console.WriteLine(prompt);

            // Reads the typed response, using an empty string if the input stream has ended.
            string input = Console.ReadLine() ?? string.Empty;

            // Parses ordinary decimal input independently of the computer's regional settings.
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal measurement))
            {
                // Returns the parsed measurement to the calling part of the workflow.
                return measurement;
            }

            // Explains how to recover when the user enters something other than a number.
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }
}
